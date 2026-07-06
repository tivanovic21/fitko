import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { clearUserIdCookie, getUserIdCookie } from '../shared/auth-cookie';

interface DashboardActivity {
  activityId: number;
  dateTime: string;
  sport: string;
  sportName: string;
  metricType: string;
  metricValue: number;
  points: number;
}

interface DashboardBreakdown {
  sport: string;
  sportName: string;
  activityCount: number;
  totalMetricValue: number;
  totalPoints: number;
}

interface UserDashboard {
  userId: string;
  firstName: string;
  lastName: string;
  totalPoints: number;
  activities: DashboardActivity[] | null;
  breakdown: DashboardBreakdown[] | null;
}

interface LeaderboardItem {
  rank: number;
  userId: string;
  firstName: string;
  lastName: string;
  totalPoints: number;
}

interface ActivityType {
  code: string;
  name: string;
  metricType: string;
  metricTypeName: string;
}

interface ChartPoint {
  label: string;
  value: number;
}

const apiBaseUrl = 'http://localhost:5118/api';

@Component({
  selector: 'app-dashboard',
  imports: [FormsModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class Dashboard {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  protected readonly dashboard = signal<UserDashboard | null>(null);
  protected readonly leaderboard = signal<LeaderboardItem[]>([]);
  protected readonly activityTypes = signal<ActivityType[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly isSubmittingActivity = signal(false);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly activityMessage = signal<string | null>(null);
  protected readonly activityError = signal<string | null>(null);
  protected readonly activitySport = signal('running');
  protected readonly activityDateTime = signal(this.toDateTimeLocalValue(new Date()));
  protected readonly distance = signal<number | null>(null);
  protected readonly duration = signal('');
  protected readonly steps = signal<number | null>(null);

  protected readonly activityCount = computed(() => this.dashboard()?.activities?.length ?? 0);
  protected readonly topSport = computed(() => this.dashboard()?.breakdown?.[0]?.sportName ?? 'No sport yet');
  protected readonly bestActivity = computed(() => {
    const activities = this.dashboard()?.activities ?? [];
    if (activities.length === 0) {
      return 'No best yet';
    }

    const best = activities.reduce((currentBest, activity) =>
      activity.points > currentBest.points ? activity : currentBest
    );
    return `${best.sportName} · ${best.points} pts`;
  });
  protected readonly activityStreak = computed(() => {
    const dates = new Set(
      (this.dashboard()?.activities ?? []).map((activity) => this.toDateKey(new Date(activity.dateTime)))
    );

    if (dates.size === 0) {
      return 0;
    }

    const latestDate = Array.from(dates).sort().at(-1);
    if (!latestDate) {
      return 0;
    }

    let streak = 0;
    const cursor = new Date(`${latestDate}T00:00:00`);

    while (dates.has(this.toDateKey(cursor))) {
      streak += 1;
      cursor.setDate(cursor.getDate() - 1);
    }

    return streak;
  });
  protected readonly recentActivities = computed(() => this.dashboard()?.activities?.slice(0, 5) ?? []);
  protected readonly breakdown = computed(() => this.dashboard()?.breakdown ?? []);
  protected readonly maxBreakdownPoints = computed(() =>
    Math.max(1, ...this.breakdown().map((item) => item.totalPoints))
  );
  protected readonly activityVolume = computed(() => {
    const totals = new Map<string, { label: string; value: number }>();

    for (const activity of this.dashboard()?.activities ?? []) {
      const date = new Date(activity.dateTime);
      const key = this.toDateKey(date);
      const label = new Intl.DateTimeFormat('en', { month: 'short', day: 'numeric' })
        .format(date);
      const existing = totals.get(key);
      totals.set(key, {
        label,
        value: (existing?.value ?? 0) + activity.points
      });
    }

    return Array.from(totals.entries())
      .sort(([left], [right]) => left.localeCompare(right))
      .map(([, point]) => point)
      .slice(-5);
  });
  protected readonly maxVolumePoints = computed(() =>
    Math.max(1, ...this.activityVolume().map((item) => item.value))
  );
  protected readonly volumeLinePoints = computed(() => this.getChartPoints(this.activityVolume(), false));
  protected readonly volumeAreaPoints = computed(() => this.getChartPoints(this.activityVolume(), true));
  protected readonly selectedActivityType = computed(() =>
    this.activityTypes().find((activityType) => activityType.code === this.activitySport())
  );
  protected readonly selectedMetricType = computed(() => this.selectedActivityType()?.metricType ?? 'distance');
  protected readonly topLeaderboard = computed(() => this.leaderboard().slice(0, 5));

  constructor() {
    this.loadPageData();
  }

  protected logout(): void {
    clearUserIdCookie();
    this.router.navigate(['/']);
  }

  protected formatMetric(activity: DashboardActivity): string {
    if (activity.metricType === 'duration') {
      const totalSeconds = Math.floor(activity.metricValue);
      const minutes = Math.floor(totalSeconds / 60);
      const seconds = totalSeconds % 60;
      return `${minutes}:${seconds.toString().padStart(2, '0')}`;
    }

    if (activity.metricType === 'distance') {
      return `${activity.metricValue.toFixed(2)} km`;
    }

    return `${activity.metricValue.toLocaleString()} steps`;
  }

  protected formatDate(value: string): string {
    return new Intl.DateTimeFormat('en', {
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit'
    }).format(new Date(value));
  }

  protected barWidth(value: number, max: number): string {
    return `${Math.max(4, Math.round((value / max) * 100))}%`;
  }

  protected chartX(index: number, count: number): number {
    return count <= 1 ? 210 : 18 + index * (384 / (count - 1));
  }

  protected chartY(value: number, max: number): number {
    return 120 - Math.max(0, Math.min(1, value / max)) * 92;
  }

  protected async logActivity(event: SubmitEvent): Promise<void> {
    event.preventDefault();

    const userId = getUserIdCookie();
    if (!userId || this.isSubmittingActivity()) {
      return;
    }

    this.activityMessage.set(null);
    this.activityError.set(null);

    const body = this.buildActivityRequest(userId);
    if (!body) {
      return;
    }

    this.isSubmittingActivity.set(true);

    try {
      await firstValueFrom(this.http.post(`${apiBaseUrl}/activities`, body));
      this.activityMessage.set('Activity logged.');
      this.resetMetricInputs();
      await this.loadPageData(false);
    } catch (error) {
      this.activityError.set(this.getErrorMessage(error));
    } finally {
      this.isSubmittingActivity.set(false);
    }
  }

  private async loadPageData(showLoading = true): Promise<void> {
    const userId = getUserIdCookie();
    if (!userId) {
      this.router.navigate(['/']);
      return;
    }

    if (showLoading) {
      this.isLoading.set(true);
    }

    this.errorMessage.set(null);

    try {
      const [dashboard, leaderboard, activityTypes] = await Promise.all([
        firstValueFrom(this.http.get<UserDashboard>(`${apiBaseUrl}/users/${encodeURIComponent(userId)}/dashboard`)),
        firstValueFrom(this.http.get<LeaderboardItem[]>(`${apiBaseUrl}/leaderboard`)),
        firstValueFrom(this.http.get<ActivityType[]>(`${apiBaseUrl}/activity-types`))
      ]);

      this.dashboard.set({
        ...dashboard,
        userId: dashboard.userId ?? '',
        firstName: dashboard.firstName ?? '',
        lastName: dashboard.lastName ?? '',
        totalPoints: dashboard.totalPoints ?? 0,
        activities: dashboard.activities ?? [],
        breakdown: dashboard.breakdown ?? []
      });
      this.leaderboard.set(leaderboard ?? []);
      this.activityTypes.set(activityTypes ?? []);

      if (!activityTypes.some((activityType) => activityType.code === this.activitySport())) {
        this.activitySport.set(activityTypes[0]?.code ?? 'running');
      }
    } catch (error) {
      this.errorMessage.set(this.getErrorMessage(error));
    } finally {
      this.isLoading.set(false);
    }
  }

  private buildActivityRequest(userId: string): object | null {
    const activityType = this.selectedActivityType();
    if (!activityType) {
      this.activityError.set('Choose an activity type.');
      return null;
    }

    if (!this.activityDateTime()) {
      this.activityError.set('Choose when the activity happened.');
      return null;
    }

    const request: {
      userId: string;
      dateTime: string;
      sport?: string;
      distance?: number;
      duration?: string;
      steps?: number;
    } = {
      userId,
      dateTime: new Date(this.activityDateTime()).toISOString()
    };

    if (activityType.code !== 'daily_steps') {
      request.sport = activityType.code;
    }

    if (activityType.metricType === 'distance') {
      if (!this.distance() || this.distance()! <= 0) {
        this.activityError.set('Enter a positive distance.');
        return null;
      }

      request.distance = this.distance()!;
    } else if (activityType.metricType === 'duration') {
      if (!this.duration().trim()) {
        this.activityError.set('Enter duration as minutes:seconds.');
        return null;
      }

      request.duration = this.duration().trim();
    } else {
      if (!this.steps() || this.steps()! <= 0) {
        this.activityError.set('Enter a positive step count.');
        return null;
      }

      request.steps = this.steps()!;
    }

    return request;
  }

  private resetMetricInputs(): void {
    this.distance.set(null);
    this.duration.set('');
    this.steps.set(null);
    this.activityDateTime.set(this.toDateTimeLocalValue(new Date()));
  }

  private getChartPoints(points: ChartPoint[], closeArea: boolean): string {
    if (points.length === 0) {
      return '';
    }

    const linePoints = points
      .map((point, index) => {
        const x = this.chartX(index, points.length);
        const y = this.chartY(point.value, this.maxVolumePoints());
        return `${x.toFixed(1)},${y.toFixed(1)}`;
      })
      .join(' ');

    if (!closeArea) {
      return linePoints;
    }

    const startX = this.chartX(0, points.length).toFixed(1);
    const endX = this.chartX(points.length - 1, points.length).toFixed(1);
    return `${startX},126 ${linePoints} ${endX},126`;
  }

  private toDateTimeLocalValue(date: Date): string {
    const offsetDate = new Date(date.getTime() - date.getTimezoneOffset() * 60000);
    return offsetDate.toISOString().slice(0, 16);
  }

  private toDateKey(date: Date): string {
    const year = date.getFullYear();
    const month = `${date.getMonth() + 1}`.padStart(2, '0');
    const day = `${date.getDate()}`.padStart(2, '0');
    return `${year}-${month}-${day}`;
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      if (error.status === 404) {
        clearUserIdCookie();
        return 'Your session no longer matches a registered user. Please login again.';
      }

      if (error.status === 0) {
        return 'Could not reach the API. Make sure the backend is running on http://localhost:5118.';
      }
    }

    return 'Could not load dashboard. Please try again.';
  }
}
