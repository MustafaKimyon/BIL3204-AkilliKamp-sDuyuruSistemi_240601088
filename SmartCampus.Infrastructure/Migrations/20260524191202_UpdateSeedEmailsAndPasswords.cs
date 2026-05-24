using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SmartCampus.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateSeedEmailsAndPasswords : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "Password" },
                values: new object[] { "ahmetyilmaz@bakircay.edu.tr", "ahmetPassword1" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "Password", "PreferredNotificationType" },
                values: new object[] { "elifkaya@bakircay.edu.tr", "elifPassword2", 2 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "Password", "PreferredNotificationType" },
                values: new object[] { "mustafakimyon@bakircay.edu.tr", "mustafaPassword3", 1 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Email", "Password", "PreferredNotificationType" },
                values: new object[] { "aysedemir@bakircay.edu.tr", "aysePassword4", 2 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Email", "Password" },
                values: new object[] { "mehmetcelik@bakircay.edu.tr", "mehmetPassword5" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Email", "Password", "PreferredNotificationType" },
                values: new object[] { "fatmasahin@bakircay.edu.tr", "fatmaPassword6", 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Email", "Password" },
                values: new object[] { "ahmet@bakircay.edu.tr", "123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Email", "Password", "PreferredNotificationType" },
                values: new object[] { "elif@bakircay.edu.tr", "123", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Email", "Password", "PreferredNotificationType" },
                values: new object[] { "mustafa@bakircay.edu.tr", "123", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Email", "Password", "PreferredNotificationType" },
                values: new object[] { "ayse@bakircay.edu.tr", "123", 0 });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Email", "Password" },
                values: new object[] { "mehmet@bakircay.edu.tr", "123" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "Email", "Password", "PreferredNotificationType" },
                values: new object[] { "fatma@bakircay.edu.tr", "123", 0 });
        }
    }
}
