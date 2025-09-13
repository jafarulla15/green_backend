using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Examination.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "ExamApplicable",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamApplicableNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableFor = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExamSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExamApplicable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamineCommittee",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamineCommitteeNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicableExamId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    ClassGroupsId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassSettingsId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CommitteeMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExamineCommittee", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Examiner",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExaminerNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInternalExaminer = table.Column<bool>(type: "bit", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Examiner", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExaminerDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExaminerId = table.Column<long>(type: "bigint", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExaminerNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FathersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EducationalQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstituteName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DesignationId = table.Column<long>(type: "bigint", nullable: false),
                    ExpertOfSubject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReligionId = table.Column<byte>(type: "tinyint", nullable: false),
                    NationalityId = table.Column<long>(type: "bigint", nullable: false),
                    NationalIdNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentVillageHouse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentRoadBlockSector = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentPostOffice = table.Column<long>(type: "bigint", nullable: true),
                    PresentPostCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentUpazila = table.Column<long>(type: "bigint", nullable: false),
                    PresentDistrict = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_ExaminerDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamineSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamineSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicableExamId = table.Column<long>(type: "bigint", nullable: false),
                    AcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    SettingDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExamineSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamineSettingDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamineSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSubjectId = table.Column<long>(type: "bigint", nullable: false),
                    ExaminerTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    ExaminerId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamineSettingDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamName",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamNameNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExamName", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamObtainedMark",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamObtainedMarkNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExamApplicableId = table.Column<long>(type: "bigint", nullable: false),
                    AcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    ObtainedMarkDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExamObtainedMark", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamQuestion",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamQuestionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExamApplicableId = table.Column<long>(type: "bigint", nullable: false),
                    AcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSubjectId = table.Column<long>(type: "bigint", nullable: false),
                    Question = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModeratedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ModeratedDate = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExamQuestion", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamRoutine",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamTakenNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InstituteId = table.Column<long>(type: "bigint", nullable: false),
                    CampusId = table.Column<long>(type: "bigint", nullable: false),
                    FacultyId = table.Column<long>(type: "bigint", nullable: true),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    ActionHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedHistory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamRoutine", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamSchedule",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamScheduleNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicableExamId = table.Column<long>(type: "bigint", nullable: false),
                    ExamScheduleDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExamSchedule", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ExamNameId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    ApplicableMonthId = table.Column<byte>(type: "tinyint", nullable: true),
                    ValidFromAcademicYear = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidToAcademicYear = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_ExamSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExamSettingDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExamSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSubjectId = table.Column<long>(type: "bigint", nullable: false),
                    FullMark = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExamScheduleAndMark = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExamSettingDetails", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExamApplicable");

            migrationBuilder.DropTable(
                name: "ExamineCommittee");

            migrationBuilder.DropTable(
                name: "Examiner");

            migrationBuilder.DropTable(
                name: "ExaminerDetails");

            migrationBuilder.DropTable(
                name: "ExamineSetting");

            migrationBuilder.DropTable(
                name: "ExamineSettingDetails");

            migrationBuilder.DropTable(
                name: "ExamName");

            migrationBuilder.DropTable(
                name: "ExamObtainedMark");

            migrationBuilder.DropTable(
                name: "ExamQuestion");

            migrationBuilder.DropTable(
                name: "ExamRoutine");

            migrationBuilder.DropTable(
                name: "ExamSchedule");

            migrationBuilder.DropTable(
                name: "ExamSetting");

            migrationBuilder.DropTable(
                name: "ExamSettingDetails");
        }
    }
}
