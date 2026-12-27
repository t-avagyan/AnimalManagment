using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace AnimalManagment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedEnumTranslations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Trancaltion",
                table: "EnumTranslations",
                newName: "Translation");

            migrationBuilder.InsertData(
                table: "EnumTranslations",
                columns: new[] { "Id", "EnumKey", "LangCode", "Translation", "Value" },
                values: new object[,]
                {
                    { 1, 1, 1, "Սպիտակ", 1 },
                    { 2, 1, 2, "White", 1 },
                    { 3, 1, 3, "Белый", 1 },
                    { 4, 1, 1, "Սև", 2 },
                    { 5, 1, 2, "Black", 2 },
                    { 6, 1, 3, "Чёрный", 2 },
                    { 7, 1, 1, "Շագանակագույն", 3 },
                    { 8, 1, 2, "Brown", 3 },
                    { 9, 1, 3, "Коричневый", 3 },
                    { 10, 1, 1, "Մոխրագույն", 4 },
                    { 11, 1, 2, "Gray", 4 },
                    { 12, 1, 3, "Серый", 4 },
                    { 13, 2, 1, "Արու", 1 },
                    { 14, 2, 2, "Male", 1 },
                    { 15, 2, 3, "Самец", 1 },
                    { 16, 2, 1, "Էգ", 2 },
                    { 17, 2, 2, "Female", 2 },
                    { 18, 2, 3, "Самка", 2 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "EnumTranslations",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.RenameColumn(
                name: "Translation",
                table: "EnumTranslations",
                newName: "Trancaltion");
        }
    }
}
