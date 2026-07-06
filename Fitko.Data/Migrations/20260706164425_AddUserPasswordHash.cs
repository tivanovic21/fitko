using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fitko.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUserPasswordHash : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PasswordHash",
                table: "Users",
                type: "TEXT",
                maxLength: 256,
                nullable: false,
                defaultValue: "v1:100000:Zml0a28tZXhpc3RpbmctdXNlcnMtdjE=:WEqBShOU+1Mig/enIMxV8KA3ypTYZEJgU6asgA/dvNM=");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PasswordHash",
                table: "Users");
        }
    }
}
