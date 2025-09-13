using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dining.Migrations
{
    public partial class persontype : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiningBoarderExternal");

            migrationBuilder.RenameColumn(
                name: "DiningBoarderId",
                table: "DiningBoarder",
                newName: "PersonId");

            migrationBuilder.RenameColumn(
                name: "BoarderTypeId",
                table: "DiningBoarder",
                newName: "PersonTypeId");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "PersonTypeId",
                table: "DiningBoarder",
                newName: "BoarderTypeId");

            migrationBuilder.RenameColumn(
                name: "PersonId",
                table: "DiningBoarder",
                newName: "DiningBoarderId");

            migrationBuilder.CreateTable(
                name: "DiningBoarderExternal",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    AboutBorder = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ActionHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CampusId = table.Column<long>(type: "bigint", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    DiningBoarderExternalNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FacultyId = table.Column<long>(type: "bigint", nullable: true),
                    FathersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstituteId = table.Column<long>(type: "bigint", nullable: false),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalIdNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalityId = table.Column<long>(type: "bigint", nullable: false),
                    PresentDistrict = table.Column<long>(type: "bigint", nullable: false),
                    PresentPostCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentPostOffice = table.Column<long>(type: "bigint", nullable: true),
                    PresentRoadBlockSector = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentUpazila = table.Column<long>(type: "bigint", nullable: false),
                    PresentVillageHouse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReligionId = table.Column<byte>(type: "tinyint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    UpdatedHistory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiningBoarderExternal", x => x.Id);
                });
        }
    }
}
