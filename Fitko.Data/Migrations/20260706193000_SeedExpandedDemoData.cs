using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitko.Data.Migrations
{
    /// <inheritdoc />
    [DbContext(typeof(FitkoDbContext))]
    [Migration("20260706193000_SeedExpandedDemoData")]
    public partial class SeedExpandedDemoData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            InsertUser(migrationBuilder, "f5f7d8db-65e0-4ec9-a58a-9448d93af101", "Ana", "Sprint");
            InsertUser(migrationBuilder, "8a3bd3b9-cc5e-4445-9d9e-ff2fa6fb5a02", "Lena", "Marathon");
            InsertUser(migrationBuilder, "88b22156-d49a-4e7d-a14d-2a7daa306203", "Ivan", "Cycle");
            InsertUser(migrationBuilder, "7ecfaee8-9074-4cf7-b7e3-8fbe7e823604", "Sara", "Swim");
            InsertUser(migrationBuilder, "a285278f-29a7-4d21-8d17-5a0b8e6d5f05", "Noah", "Steps");

            InsertActivity(migrationBuilder, "Toni", "Test", "running", "2026-06-20 07:10:00+00:00", "2.800", 280);
            InsertActivity(migrationBuilder, "Toni", "Test", "cycling", "2026-06-23 18:25:00+00:00", "16.000", 400);
            InsertActivity(migrationBuilder, "Toni", "Test", "swimming", "2026-06-27 10:15:00+00:00", "1500.000", 375);
            InsertActivity(migrationBuilder, "Toni", "Test", "gym", "2026-06-29 17:30:00+00:00", "2400.000", 200);

            InsertActivity(migrationBuilder, "Marko", "Markić", "walking", "2026-06-19 08:45:00+00:00", "5.500", 275);
            InsertActivity(migrationBuilder, "Marko", "Markić", "running", "2026-06-22 19:05:00+00:00", "6.200", 620);
            InsertActivity(migrationBuilder, "Marko", "Markić", "daily_steps", "2026-06-26 21:00:00+00:00", "13200.000", 132);
            InsertActivity(migrationBuilder, "Marko", "Markić", "swimming", "2026-06-30 06:50:00+00:00", "2100.000", 525);

            InsertActivity(migrationBuilder, "Ana", "Sprint", "running", "2026-06-18 06:40:00+00:00", "7.200", 720);
            InsertActivity(migrationBuilder, "Ana", "Sprint", "gym", "2026-06-21 18:15:00+00:00", "2700.000", 225);
            InsertActivity(migrationBuilder, "Ana", "Sprint", "running", "2026-06-25 07:00:00+00:00", "8.100", 810);
            InsertActivity(migrationBuilder, "Ana", "Sprint", "daily_steps", "2026-06-28 20:30:00+00:00", "14150.000", 141);
            InsertActivity(migrationBuilder, "Ana", "Sprint", "cycling", "2026-07-02 16:10:00+00:00", "32.000", 800);
            InsertActivity(migrationBuilder, "Ana", "Sprint", "running", "2026-07-06 06:55:00+00:00", "9.400", 940);

            InsertActivity(migrationBuilder, "Lena", "Marathon", "walking", "2026-06-19 06:20:00+00:00", "10.000", 500);
            InsertActivity(migrationBuilder, "Lena", "Marathon", "running", "2026-06-24 06:15:00+00:00", "11.300", 1130);
            InsertActivity(migrationBuilder, "Lena", "Marathon", "gym", "2026-06-27 18:20:00+00:00", "3600.000", 300);
            InsertActivity(migrationBuilder, "Lena", "Marathon", "running", "2026-07-01 06:30:00+00:00", "12.000", 1200);
            InsertActivity(migrationBuilder, "Lena", "Marathon", "daily_steps", "2026-07-05 21:10:00+00:00", "18500.000", 185);

            InsertActivity(migrationBuilder, "Ivan", "Cycle", "cycling", "2026-06-18 17:30:00+00:00", "28.000", 700);
            InsertActivity(migrationBuilder, "Ivan", "Cycle", "cycling", "2026-06-22 18:10:00+00:00", "41.500", 1037);
            InsertActivity(migrationBuilder, "Ivan", "Cycle", "running", "2026-06-29 07:45:00+00:00", "5.000", 500);
            InsertActivity(migrationBuilder, "Ivan", "Cycle", "cycling", "2026-07-03 18:25:00+00:00", "45.000", 1125);
            InsertActivity(migrationBuilder, "Ivan", "Cycle", "gym", "2026-07-06 19:00:00+00:00", "1800.000", 150);

            InsertActivity(migrationBuilder, "Sara", "Swim", "swimming", "2026-06-20 08:00:00+00:00", "2400.000", 600);
            InsertActivity(migrationBuilder, "Sara", "Swim", "swimming", "2026-06-25 08:15:00+00:00", "3000.000", 750);
            InsertActivity(migrationBuilder, "Sara", "Swim", "walking", "2026-06-30 18:35:00+00:00", "8.000", 400);
            InsertActivity(migrationBuilder, "Sara", "Swim", "swimming", "2026-07-04 09:20:00+00:00", "2700.000", 675);
            InsertActivity(migrationBuilder, "Sara", "Swim", "daily_steps", "2026-07-06 20:10:00+00:00", "12100.000", 121);

            InsertActivity(migrationBuilder, "Noah", "Steps", "daily_steps", "2026-06-18 22:00:00+00:00", "16200.000", 162);
            InsertActivity(migrationBuilder, "Noah", "Steps", "daily_steps", "2026-06-21 22:00:00+00:00", "20400.000", 204);
            InsertActivity(migrationBuilder, "Noah", "Steps", "walking", "2026-06-26 07:40:00+00:00", "9.600", 480);
            InsertActivity(migrationBuilder, "Noah", "Steps", "daily_steps", "2026-07-01 22:00:00+00:00", "22500.000", 225);
            InsertActivity(migrationBuilder, "Noah", "Steps", "cycling", "2026-07-05 12:10:00+00:00", "22.000", 550);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
                DELETE FROM Users
                WHERE Uid IN (
                    'f5f7d8db-65e0-4ec9-a58a-9448d93af101',
                    '8a3bd3b9-cc5e-4445-9d9e-ff2fa6fb5a02',
                    '88b22156-d49a-4e7d-a14d-2a7daa306203',
                    '7ecfaee8-9074-4cf7-b7e3-8fbe7e823604',
                    'a285278f-29a7-4d21-8d17-5a0b8e6d5f05'
                );
                """);

            migrationBuilder.Sql("""
                DELETE FROM Activities
                WHERE OccurredAtUtc < '2026-07-01 00:00:00+00:00';
                """);
        }

        private static void InsertUser(
            MigrationBuilder migrationBuilder,
            string uid,
            string firstName,
            string lastName)
        {
            migrationBuilder.Sql($"""
                INSERT INTO Users (Uid, FirstName, LastName)
                SELECT '{uid}', '{firstName}', '{lastName}'
                WHERE NOT EXISTS (
                    SELECT 1
                    FROM Users
                    WHERE UPPER(FirstName) = UPPER('{firstName}')
                      AND UPPER(LastName) = UPPER('{lastName}')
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
                WHERE UPPER(users.FirstName) = UPPER('{firstName}') AND UPPER(users.LastName) = UPPER('{lastName}')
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
