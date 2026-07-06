import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, computed, inject, signal } from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { firstValueFrom } from 'rxjs';
import { clearUserIdCookie, getUserIdCookie, setUserIdCookie } from '../shared/auth-cookie';

interface LeaderboardRankPoint {
  label: string;
  rank: number;
}

interface LeaderboardItem {
  rank: number;
  userId: string;
  firstName: string;
  lastName: string;
  totalPoints: number;
  previousRank: number | null;
  rankChange: number;
  trend: LeaderboardRankPoint[] | null;
}

interface AuthResponse {
  userId: string;
}

interface AuthErrorResponse {
  message?: string;
  errors?: string[];
}

const apiBaseUrl = 'http://localhost:5118/api';
type LeaderboardPeriod = 'all' | 'last7days';
type AuthMode = 'login' | 'register';

@Component({
  selector: 'app-leaderboard',
  imports: [FormsModule, RouterLink],
  templateUrl: './leaderboard.html',
  styleUrl: './leaderboard.scss'
})
export class Leaderboard {
  private readonly http = inject(HttpClient);
  private readonly router = inject(Router);

  protected readonly users = signal<LeaderboardItem[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal<string | null>(null);
  protected readonly period = signal<LeaderboardPeriod>('all');
  protected readonly currentUserId = signal(getUserIdCookie());
  protected readonly authMode = signal<AuthMode | null>(null);
  protected readonly firstName = signal('');
  protected readonly lastName = signal('');
  protected readonly isSubmittingAuth = signal(false);
  protected readonly authError = signal<string | null>(null);
  protected readonly podium = computed(() => this.users().slice(0, 3));
  protected readonly maxPoints = computed(() => Math.max(1, ...this.users().map((user) => user.totalPoints)));
  protected readonly isLoggedIn = computed(() => Boolean(this.currentUserId()));

  constructor() {
    this.loadLeaderboard();
  }

  protected logout(): void {
    clearUserIdCookie();
    this.currentUserId.set(null);
  }

  protected openAuth(mode: AuthMode): void {
    this.authMode.set(mode);
    this.authError.set(null);
  }

  protected closeAuth(): void {
    if (this.isSubmittingAuth()) {
      return;
    }

    this.authMode.set(null);
    this.authError.set(null);
  }

  protected async submitAuth(event: SubmitEvent): Promise<void> {
    event.preventDefault();

    if (!this.authMode() || this.isSubmittingAuth()) {
      return;
    }

    const firstName = this.firstName().trim();
    const lastName = this.lastName().trim();

    if (!firstName || !lastName) {
      this.authError.set('First name and last name are required.');
      return;
    }

    this.isSubmittingAuth.set(true);
    this.authError.set(null);

    try {
      const response = await firstValueFrom(
        this.http.post<AuthResponse>(`${apiBaseUrl}/auth/${this.authMode()}`, {
          firstName,
          lastName
        })
      );

      setUserIdCookie(response.userId);
      this.currentUserId.set(response.userId);
      this.authMode.set(null);
      this.router.navigate(['/dashboard']);
    } catch (error) {
      this.authError.set(this.getAuthErrorMessage(error));
    } finally {
      this.isSubmittingAuth.set(false);
    }
  }

  protected trendLabel(user: LeaderboardItem): string {
    if (user.rankChange > 0) {
      return `Up ${user.rankChange}`;
    }

    if (user.rankChange < 0) {
      return `Down ${Math.abs(user.rankChange)}`;
    }

    return '';
  }

  protected trendClass(user: LeaderboardItem): string {
    if (user.rankChange > 0) {
      return 'trend-pill trend-pill--up';
    }

    if (user.rankChange < 0) {
      return 'trend-pill trend-pill--down';
    }

    return '';
  }

  protected pointsWidth(points: number): string {
    return `${Math.max(3, Math.round((points / this.maxPoints()) * 100))}%`;
  }

  protected async changePeriod(period: LeaderboardPeriod): Promise<void> {
    if (this.period() === period) {
      return;
    }

    this.period.set(period);
    await this.loadLeaderboard(false);
  }

  protected sparklinePoints(user: LeaderboardItem): string {
    const trend = user.trend ?? [];
    if (trend.length === 0) {
      return '4,22 156,22';
    }

    const maxRank = Math.max(1, ...trend.map((point) => point.rank), this.users().length);
    const width = 152;
    const height = 36;
    const step = trend.length === 1 ? 0 : width / (trend.length - 1);

    return trend
      .map((point, index) => {
        const x = 4 + index * step;
        const y = 4 + ((point.rank - 1) / Math.max(1, maxRank - 1)) * (height - 8);
        return `${x.toFixed(1)},${y.toFixed(1)}`;
      })
      .join(' ');
  }

  private async loadLeaderboard(showLoading = true): Promise<void> {
    if (showLoading) {
      this.isLoading.set(true);
    }

    this.errorMessage.set(null);

    try {
      const users = await firstValueFrom(
        this.http.get<LeaderboardItem[]>(`${apiBaseUrl}/leaderboard?period=${this.period()}`)
      );
      this.users.set((users ?? []).map((user) => ({ ...user, trend: user.trend ?? [] })));
    } catch (error) {
      this.errorMessage.set(this.getErrorMessage(error));
    } finally {
      this.isLoading.set(false);
    }
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse && error.status === 0) {
      return 'Could not reach the API. Make sure the backend is running on http://localhost:5118.';
    }

    return 'Could not load leaderboard. Please try again.';
  }

  private getAuthErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse) {
      const body = error.error as AuthErrorResponse | null;

      if (body?.message) {
        return body.message;
      }

      if (error.status === 404) {
        return 'No player exists with that first and last name. Register first.';
      }

      if (error.status === 409) {
        return 'A player with that first and last name already exists. Login instead.';
      }

      if (error.status === 0) {
        return 'Could not reach the API. Make sure the backend is running on http://localhost:5118.';
      }
    }

    return 'Something went wrong. Please try again.';
  }
}
