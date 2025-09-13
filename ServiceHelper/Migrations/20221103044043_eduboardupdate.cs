using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceHelper.Migrations
{
    public partial class eduboardupdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PrevBoardUniversityName",
                table: "EducationBoard",
                newName: "Note");

            migrationBuilder.RenameColumn(
                name: "ClassSettingsId",
                table: "EducationBoard",
                newName: "BoardUniversityName");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Note",
                table: "EducationBoard",
                newName: "PrevBoardUniversityName");

            migrationBuilder.RenameColumn(
                name: "BoardUniversityName",
                table: "EducationBoard",
                newName: "ClassSettingsId");
        }
    }
}
