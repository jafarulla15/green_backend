using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Fee.Migrations
{
    public partial class fessNo : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FeeNo",
                table: "Fees",
                newName: "FeesNo");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "FeesNo",
                table: "Fees",
                newName: "FeeNo");
        }
    }
}
