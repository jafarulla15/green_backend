using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examination.Migrations
{
    public partial class examinerDetailsEmit : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExaminerDetails");

            migrationBuilder.DropColumn(
                name: "IsInternalExaminer",
                table: "Examiner");

            migrationBuilder.RenameColumn(
                name: "EmployeeId",
                table: "Examiner",
                newName: "PersonId");

            migrationBuilder.AddColumn<byte>(
                name: "PersonTypeId",
                table: "Examiner",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PersonTypeId",
                table: "Examiner");

            migrationBuilder.RenameColumn(
                name: "PersonId",
                table: "Examiner",
                newName: "EmployeeId");

            migrationBuilder.AddColumn<bool>(
                name: "IsInternalExaminer",
                table: "Examiner",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.CreateTable(
                name: "ExaminerDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ActionHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CampusId = table.Column<long>(type: "bigint", nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    DesignationId = table.Column<long>(type: "bigint", nullable: false),
                    EducationalQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExaminerId = table.Column<long>(type: "bigint", nullable: true),
                    ExaminerNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpertOfSubject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FacultyId = table.Column<long>(type: "bigint", nullable: true),
                    FathersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstituteId = table.Column<long>(type: "bigint", nullable: false),
                    InstituteName = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExaminerDetails", x => x.Id);
                });
        }
    }
}
