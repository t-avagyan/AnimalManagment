using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimalManagment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddCreatedByUserId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedUserId",
                table: "Animals");

            migrationBuilder.AddColumn<string>(
                name: "CreatedByUserId",
                table: "Animals",
                type: "nvarchar(450)",
                maxLength: 450,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CreatedByUserId",
                table: "Animals");

            migrationBuilder.AddColumn<string>(
                name: "CreatedUserId",
                table: "Animals",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }
    }
}
