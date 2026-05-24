using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartCampus.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateAuthorRelationAndSeedUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Ahmet Yılmaz");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Department", "Email", "Name", "Password", "PreferredNotificationType", "Role" },
                values: new object[] { 2, "Bilgisayar Mühendisliği", "elif@bakircay.edu.tr", "Elif Kaya", "123", 0, 1 });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Name", "Password", "PreferredNotificationType", "Role", "StudentNumber" },
                values: new object[,]
                {
                    { 3, "mustafa@bakircay.edu.tr", "Mustafa Kimyon", "123", 0, 0, "210000000" },
                    { 4, "ayse@bakircay.edu.tr", "Ayşe Demir", "123", 0, 0, "210000001" },
                    { 5, "mehmet@bakircay.edu.tr", "Mehmet Çelik", "123", 0, 0, "210000002" },
                    { 6, "fatma@bakircay.edu.tr", "Fatma Şahin", "123", 0, 0, "210000003" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Announcements_AuthorId",
                table: "Announcements",
                column: "AuthorId");

            migrationBuilder.AddForeignKey(
                name: "FK_Announcements_Users_AuthorId",
                table: "Announcements",
                column: "AuthorId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Announcements_Users_AuthorId",
                table: "Announcements");

            migrationBuilder.DropIndex(
                name: "IX_Announcements_AuthorId",
                table: "Announcements");

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "Name",
                value: "Ahmet Hoca");

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "Email", "Name", "Password", "PreferredNotificationType", "Role", "StudentNumber" },
                values: new object[] { 2, "mustafa@bakircay.edu.tr", "Mustafa Kimyon", "123", 0, 0, "210000000" });
        }
    }
}
