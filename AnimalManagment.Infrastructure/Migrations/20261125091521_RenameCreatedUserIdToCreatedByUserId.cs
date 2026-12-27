using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AnimalManagment.Infrastructure.Migrations
{
    public partial class RenameCreatedUserIdToCreatedByUserId : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF COL_LENGTH('dbo.Animals', 'CreatedUserId') IS NOT NULL
                   AND COL_LENGTH('dbo.Animals', 'CreatedByUserId') IS NULL
                BEGIN
                    EXEC sp_rename
                        'dbo.Animals.CreatedUserId',
                        'CreatedByUserId',
                        'COLUMN';
                END
            ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                IF COL_LENGTH('dbo.Animals', 'CreatedByUserId') IS NOT NULL
                   AND COL_LENGTH('dbo.Animals', 'CreatedUserId') IS NULL
                BEGIN
                    EXEC sp_rename
                        'dbo.Animals.CreatedByUserId',
                        'CreatedUserId',
                        'COLUMN';
                END
            ");
        }
    }
}