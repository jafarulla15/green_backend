using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Education.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "CharacterReport",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    CharecterReportNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    PersonId = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rating = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Decision = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_CharacterReport", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassGroup",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ClassGroupNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GroupName = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ClassGroup", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassName",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ClassNameNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ClassName", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassPeriod",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    PeriodName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PeriodSequence = table.Column<byte>(type: "tinyint", nullable: false),
                    ClassPeriodNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PeriodKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShiftId = table.Column<long>(type: "bigint", nullable: false),
                    PeriodFromTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    PeriodEndTime = table.Column<TimeSpan>(type: "time", nullable: false),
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
                    table.PrimaryKey("PK_ClassPeriod", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassRoutine",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ClassRoutineNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShiftId = table.Column<long>(type: "bigint", nullable: true),
                    AcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PublishBy = table.Column<long>(type: "bigint", nullable: true),
                    PublishDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_ClassRoutine", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassRoutineDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ClassRoutineId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSubjectId = table.Column<long>(type: "bigint", nullable: false),
                    SubjectTeacherId = table.Column<long>(type: "bigint", nullable: false),
                    ClassDayId = table.Column<byte>(type: "tinyint", nullable: false),
                    ClassPeriodId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ClassRoutineDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ClassSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassLevelId = table.Column<byte>(type: "tinyint", nullable: false),
                    ClassGroupId = table.Column<long>(type: "bigint", nullable: false),
                    ClassNameId = table.Column<long>(type: "bigint", nullable: false),
                    ClassKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sequence = table.Column<int>(type: "int", nullable: false),
                    Admissible = table.Column<bool>(type: "bit", nullable: false),
                    IsPrevEduQual = table.Column<bool>(type: "bit", nullable: false),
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
                    table.PrimaryKey("PK_ClassSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassSubject",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ClassSubjectNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubjectId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    SubjectCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ClassSubject", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ClassWorkAndHomeWork",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ClassWorkAndHomeWorkNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClassRoutineDetailsId = table.Column<long>(type: "bigint", nullable: false),
                    ClassWorkTopics = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HomeWorkTopics = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ClassWorkAndHomeWork", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeeCollection",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FeeCollectionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeCollectionNoUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    CollectionModeId = table.Column<byte>(type: "tinyint", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Instrument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CollectedBy = table.Column<long>(type: "bigint", nullable: false),
                    CollectedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_FeeCollection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeeCollectionDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FeeCollectionId = table.Column<long>(type: "bigint", nullable: false),
                    FeeId = table.Column<long>(type: "bigint", nullable: false),
                    FeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeCollectionDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeeDeduction",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FeeDeductionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeDeductionNoUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Instrument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeductedBy = table.Column<long>(type: "bigint", nullable: false),
                    DeductedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_FeeDeduction", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeeDeductionDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FeeDeductionId = table.Column<long>(type: "bigint", nullable: false),
                    FeeId = table.Column<long>(type: "bigint", nullable: false),
                    FeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_FeeDeductionDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeePayable",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    FeePayableNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeId = table.Column<long>(type: "bigint", nullable: false),
                    FeeSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<int>(type: "int", nullable: false),
                    FeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicableFor = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_FeePayable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Fees",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FeesNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Description = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Fees", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FeeSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FeeSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassSettingsId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FeeId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    FeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    NotApplicableForWhom = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ValidFromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApplicableForDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_FeeSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ShiftSection",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ShiftSectionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShiftSectionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShiftSectionKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    EndTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_ShiftSection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Student",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ApplicantNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplyingInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ClassRoll = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BasicInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GardianInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EducationalQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExtraQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LatestStudentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StudentHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Student", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentAttendance",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    AttendanceDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_StudentAttendance", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentDocument",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StudentDocument", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentGurdian",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    StudentGurdianNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    DistrictId = table.Column<long>(type: "bigint", nullable: false),
                    UpazilaId = table.Column<long>(type: "bigint", nullable: false),
                    PostOfficeId = table.Column<long>(type: "bigint", nullable: false),
                    PostCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoadBlockSector = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VillageHouse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationShipId = table.Column<long>(type: "bigint", nullable: false),
                    GuardianName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfessionId = table.Column<long>(type: "bigint", nullable: false),
                    otherProfession = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_StudentGurdian", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentLeaveApplication",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    StudentLeaveApplicationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedFromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedTo = table.Column<long>(type: "bigint", nullable: false),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    LeaveSubject = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApprovedFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedTo = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_StudentLeaveApplication", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StudentLeaveApplicationSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    StudentLeaveApplicationSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassSettingId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_StudentLeaveApplicationSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Subject",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SubjectNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubjectName = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Subject", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWAllocationPayable",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SwAllocationPayableNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CandidateId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    AllocationId = table.Column<long>(type: "bigint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ApplicableDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CapturedBy = table.Column<long>(type: "bigint", nullable: false),
                    CaptureDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_SWAllocationPayable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationAllocation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationAllocationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllocationNote = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    ValidFromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_SWDonationAllocation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationAllocationDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationAllocationId = table.Column<long>(type: "bigint", nullable: false),
                    CandidateId = table.Column<long>(type: "bigint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SWDonationAllocationDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationCandidate",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationCandidateNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StudentId = table.Column<long>(type: "bigint", nullable: false),
                    CandidateName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CandidateBasicInfo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CandidatePhoto = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    GurdianInformation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AdmissionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FinancialStatus = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppliedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppliedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Recomend = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SignedApplicaitonCopy = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_SWDonationCandidate", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationCollection",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationCollectionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonationCollectionNoUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonorId = table.Column<long>(type: "bigint", nullable: false),
                    CollectionModeId = table.Column<byte>(type: "tinyint", nullable: false),
                    DonationTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Instrument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CollectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ResponsibleId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_SWDonationCollection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationCollectionDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationCollectionId = table.Column<long>(type: "bigint", nullable: false),
                    DonationSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SWDonationCollectionDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationDistribution",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationDistributionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CandidateId = table.Column<long>(type: "bigint", nullable: false),
                    DistributionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ExpenseHeadId = table.Column<long>(type: "bigint", nullable: false),
                    VoucherId = table.Column<long>(type: "bigint", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponsibleId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_SWDonationDistribution", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationDistributionDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationDistributionId = table.Column<long>(type: "bigint", nullable: false),
                    AllocationId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SWDonationDistributionDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationHead",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationHeadNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonationParentId = table.Column<long>(type: "bigint", nullable: true),
                    DonationHeadName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonationTypeId = table.Column<byte>(type: "tinyint", nullable: true),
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
                    table.PrimaryKey("PK_SWDonationHead", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationPayable",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationPayableNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonorId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    DonationSettingId = table.Column<long>(type: "bigint", nullable: false),
                    DonationTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ApplicableFor = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_SWDonationPayable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonationSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonationSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DonorId = table.Column<long>(type: "bigint", nullable: false),
                    DonationHeadId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    DonationAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DonationTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    FromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ToDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_SWDonationSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SWDonor",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DonorNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FathersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddressVillageHouse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddressRoadBlockSector = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddressPostOffice = table.Column<long>(type: "bigint", nullable: true),
                    AddressPostCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AddressUpazila = table.Column<long>(type: "bigint", nullable: true),
                    AddressDistrict = table.Column<long>(type: "bigint", nullable: false),
                    AddressCountry = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_SWDonor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Syllabus",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SyllabusNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ClassSubjectId = table.Column<long>(type: "bigint", nullable: false),
                    ValidFromAcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    ValidToAcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    SyllabusDescription = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TextBookRecommandation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CourseDuration = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Syllabus", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "CharacterReport");

            migrationBuilder.DropTable(
                name: "ClassGroup");

            migrationBuilder.DropTable(
                name: "ClassName");

            migrationBuilder.DropTable(
                name: "ClassPeriod");

            migrationBuilder.DropTable(
                name: "ClassRoutine");

            migrationBuilder.DropTable(
                name: "ClassRoutineDetails");

            migrationBuilder.DropTable(
                name: "ClassSetting");

            migrationBuilder.DropTable(
                name: "ClassSubject");

            migrationBuilder.DropTable(
                name: "ClassWorkAndHomeWork");

            migrationBuilder.DropTable(
                name: "FeeCollection");

            migrationBuilder.DropTable(
                name: "FeeCollectionDetails");

            migrationBuilder.DropTable(
                name: "FeeDeduction");

            migrationBuilder.DropTable(
                name: "FeeDeductionDetails");

            migrationBuilder.DropTable(
                name: "FeePayable");

            migrationBuilder.DropTable(
                name: "Fees");

            migrationBuilder.DropTable(
                name: "FeeSetting");

            migrationBuilder.DropTable(
                name: "ShiftSection");

            migrationBuilder.DropTable(
                name: "Student");

            migrationBuilder.DropTable(
                name: "StudentAttendance");

            migrationBuilder.DropTable(
                name: "StudentDocument");

            migrationBuilder.DropTable(
                name: "StudentGurdian");

            migrationBuilder.DropTable(
                name: "StudentLeaveApplication");

            migrationBuilder.DropTable(
                name: "StudentLeaveApplicationSetting");

            migrationBuilder.DropTable(
                name: "Subject");

            migrationBuilder.DropTable(
                name: "SWAllocationPayable");

            migrationBuilder.DropTable(
                name: "SWDonationAllocation");

            migrationBuilder.DropTable(
                name: "SWDonationAllocationDetails");

            migrationBuilder.DropTable(
                name: "SWDonationCandidate");

            migrationBuilder.DropTable(
                name: "SWDonationCollection");

            migrationBuilder.DropTable(
                name: "SWDonationCollectionDetails");

            migrationBuilder.DropTable(
                name: "SWDonationDistribution");

            migrationBuilder.DropTable(
                name: "SWDonationDistributionDetails");

            migrationBuilder.DropTable(
                name: "SWDonationHead");

            migrationBuilder.DropTable(
                name: "SWDonationPayable");

            migrationBuilder.DropTable(
                name: "SWDonationSetting");

            migrationBuilder.DropTable(
                name: "SWDonor");

            migrationBuilder.DropTable(
                name: "Syllabus");
        }
    }
}
