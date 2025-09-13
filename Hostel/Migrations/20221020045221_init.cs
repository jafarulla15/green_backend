using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hostel.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HostelBoarder",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HostelBoarderNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BoarderTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    BoarderId = table.Column<long>(type: "bigint", nullable: false),
                    BoarderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HostelId = table.Column<long>(type: "bigint", nullable: true),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    InstituteId = table.Column<long>(type: "bigint", nullable: false),
                    CampusId = table.Column<long>(type: "bigint", nullable: false),
                    FacultyId = table.Column<long>(type: "bigint", nullable: true),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    ActionHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedHistory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HostelBoarder", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HostelName",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HostelNameNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HostelType = table.Column<byte>(type: "tinyint", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfFloor = table.Column<byte>(type: "tinyint", nullable: false),
                    FloorWithRoom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    InstituteId = table.Column<long>(type: "bigint", nullable: false),
                    CampusId = table.Column<long>(type: "bigint", nullable: false),
                    FacultyId = table.Column<long>(type: "bigint", nullable: true),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    ActionHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedHistory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HostelName", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HostelSeatAllocationAndVacant",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HostelSeatAllocationAndVacantNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsAllowcation = table.Column<bool>(type: "bit", nullable: false),
                    HostelId = table.Column<long>(type: "bigint", nullable: false),
                    AllocationAndVacantDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AllocationAndVacanDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    InstituteId = table.Column<long>(type: "bigint", nullable: false),
                    CampusId = table.Column<long>(type: "bigint", nullable: false),
                    FacultyId = table.Column<long>(type: "bigint", nullable: true),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    ActionHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedHistory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HostelSeatAllocationAndVacant", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HostelBoarder");

            migrationBuilder.DropTable(
                name: "HostelName");

            migrationBuilder.DropTable(
                name: "HostelSeatAllocationAndVacant");
        }
    }
}
