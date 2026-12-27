using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimalManagment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEnumTranslations : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EnumTranslations",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EnumKey = table.Column<int>(type: "int", nullable: false),
                    Value = table.Column<int>(type: "int", nullable: false),
                    LangCode = table.Column<int>(type: "int", nullable: false),
                    Trancaltion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EnumTranslations", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_EnumTranslations_EnumKey_Value_LangCode",
                table: "EnumTranslations",
                columns: new[] { "EnumKey", "Value", "LangCode" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "EnumTranslations");
        }
    }
}
