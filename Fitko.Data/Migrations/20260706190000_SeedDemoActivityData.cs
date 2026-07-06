using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitko.Data.Migrations
{
    /// <inheritdoc />
    public partial class SeedDemoActivityData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            InsertActivity(migrationBuilder, "Toni", "Test", "running", "2026-07-01 08:20:00+00:00", "3.200", 320);
            InsertActivity(migrationBuilder, "Toni", "Test", "walking", "2026-07-02 18:10:00+00:00", "6.400", 320);
            InsertActivity(migrationBuilder, "Toni", "Test", "gym", "2026-07-03 17:40:00+00:00", "2100.000", 175);
            InsertActivity(migrationBuilder, "Toni", "Test", "daily_steps", "2026-07-04 09:05:00+00:00", "9200.000", 92);
            InsertActivity(migrationBuilder, "Toni", "Test", "running", "2026-07-05 07:30:00+00:00", "4.750", 475);

            InsertActivity(migrationBuilder, "Marko", "Markić", "cycling", "2026-07-01 12:30:00+00:00", "18.000", 450);
            InsertActivity(migrationBuilder, "Marko", "Markić", "swimming", "2026-07-02 07:50:00+00:00", "1800.000", 450);
            InsertActivity(migrationBuilder, "Marko", "Markić", "running", "2026-07-03 19:15:00+00:00", "4.100", 410);
            InsertActivity(migrationBuilder, "Marko", "Markić", "daily_steps", "2026-07-04 15:20:00+00:00", "7600.000", 76);
            InsertActivity(migrationBuilder, "Marko", "Markić", "gym", "2026-07-05 18:45:00+00:00", "1500.000", 125);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM Activities
                WHERE OccurredAtUtc IN (
                    '2026-07-01 08:20:00+00:00',
                    '2026-07-02 18:10:00+00:00',
                    '2026-07-03 17:40:00+00:00',
                    '2026-07-04 09:05:00+00:00',
                    '2026-07-05 07:30:00+00:00',
                    '2026-07-01 12:30:00+00:00',
                    '2026-07-02 07:50:00+00:00',
                    '2026-07-03 19:15:00+00:00',
                    '2026-07-04 15:20:00+00:00',
                    '2026-07-05 18:45:00+00:00'
                );
                """);
        }

        private static void InsertActivity(
            MigrationBuilder migrationBuilder,
            string firstName,
            string lastName,
            string activityCode,
            string occurredAtUtc,
            string metricValue,
            int points)
        {
            migrationBuilder.Sql($"""
                INSERT INTO Activities (UserId, ActivityTypeId, OccurredAtUtc, MetricValue, Points, CreatedAtUtc)
                SELECT users.Id, activityTypes.Id, '{occurredAtUtc}', '{metricValue}', {points}, '{occurredAtUtc}'
                FROM Users users
                JOIN ActivityTypes activityTypes ON activityTypes.Code = '{activityCode}'
                WHERE users.FirstName = '{firstName}' AND users.LastName = '{lastName}'
                  AND NOT EXISTS (
                      SELECT 1
                      FROM Activities activities
                      WHERE activities.UserId = users.Id
                        AND activities.ActivityTypeId = activityTypes.Id
                        AND activities.OccurredAtUtc = '{occurredAtUtc}'
                  );
                """);
        }
    }
}
