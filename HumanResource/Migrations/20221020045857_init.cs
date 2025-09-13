using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HumanResource.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BiometricInfo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BiometricInfoNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PersonTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    PersonId = table.Column<long>(type: "bigint", nullable: false),
                    PersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Password = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CardNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_BiometricInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Designation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DesignationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DesignationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeTypeId = table.Column<long>(type: "bigint", nullable: false),
                    PayScaleGrade = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_Designation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Employee",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FirstName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LastName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IndexNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResidanceMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    JoiningDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TerminationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ClassLevelId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassGroupId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassSettingId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SalaryTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    DesignationId = table.Column<long>(type: "bigint", nullable: false),
                    SubjectId = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_Employee", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAcquiredLeave",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAcquiredLeaveNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    LeaveSettingId = table.Column<long>(type: "bigint", nullable: false),
                    AppliedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LeaveNameId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    AcquiredLeave = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeAcquiredLeave", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAcquiredLeaveName",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAcquiredLeaveNameNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sequence = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_EmployeeAcquiredLeaveName", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAcquiredLeaveSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAcquiredLeaveSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeaveNameId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    AllocatedLeave = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeAcquiredLeaveSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAddress",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    PresentVillageHouse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentRoadBlockSector = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentPostOffice = table.Column<long>(type: "bigint", nullable: false),
                    PresentPostCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PresentUpazila = table.Column<long>(type: "bigint", nullable: false),
                    PresentDistrict = table.Column<long>(type: "bigint", nullable: false),
                    PermanentVillageHouse = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentRoadBlockSector = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentPostOffice = table.Column<long>(type: "bigint", nullable: false),
                    PermanentPostCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PermanentUpazila = table.Column<long>(type: "bigint", nullable: false),
                    PermanentDistrict = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAddress", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAllowanceName",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAllowanceNameNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Sequence = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_EmployeeAllowanceName", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAllowancePayable",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAllowancePayableNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    AllowanceSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeAllowancePayable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAllowanceSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAllowanceSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AllowanceNameId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_EmployeeAllowanceSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAllowanceSettingDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    AllowanceSettingId = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAllowanceSettingDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAttendance",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAttendanceNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ShiftSectionId = table.Column<long>(type: "bigint", nullable: true),
                    AcademicYearId = table.Column<long>(type: "bigint", nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DayTypeId = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeAttendance", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAttendanceDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAttendenceId = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    InTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    OutTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    TypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    StatusId = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeAttendanceDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAttendanceTimeSchedule",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAttendanceTimeScheduleNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EntryTimeStart = table.Column<TimeSpan>(type: "time", nullable: false),
                    OfficeTimeStart = table.Column<TimeSpan>(type: "time", nullable: false),
                    LateCountStart = table.Column<TimeSpan>(type: "time", nullable: false),
                    LateCountEnd = table.Column<TimeSpan>(type: "time", nullable: false),
                    OutTimeStart = table.Column<TimeSpan>(type: "time", nullable: false),
                    OfficeTimeEnd = table.Column<TimeSpan>(type: "time", nullable: false),
                    OutTimeEnd = table.Column<TimeSpan>(type: "time", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeAttendanceTimeSchedule", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeAvailedLeave",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAvailedLeaveNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    LeaveNameId = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    AvailedFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AvailedTo = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeAvailedLeave", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeBasicInfo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    FathersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FathersProfession = table.Column<byte>(type: "tinyint", nullable: false),
                    MothersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReligionId = table.Column<byte>(type: "tinyint", nullable: false),
                    NationalityId = table.Column<long>(type: "bigint", nullable: false),
                    CitizenShipStatusId = table.Column<byte>(type: "tinyint", nullable: false),
                    CountryOfBirthId = table.Column<long>(type: "bigint", nullable: false),
                    DistictOfBirthId = table.Column<long>(type: "bigint", nullable: true),
                    OtherDistricOfBirth = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GenderId = table.Column<byte>(type: "tinyint", nullable: false),
                    BirthRegNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalIdno = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PassportNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Height = table.Column<float>(type: "real", nullable: false),
                    BloodGroupId = table.Column<byte>(type: "tinyint", nullable: false),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeBasicInfo", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeDocument",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FileName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeDocument", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeEduQual",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    ExamName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RegistrationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RollNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BordorUniversity = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SubjectName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PassingYear = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Result = table.Column<byte>(type: "tinyint", nullable: false),
                    Gpascale = table.Column<byte>(type: "tinyint", nullable: true),
                    ResultCgpa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeEduQual", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeLeaveApplication",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeLeaveApplicationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AppliedTo = table.Column<long>(type: "bigint", nullable: false),
                    LeaveNameId = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    AppliedFromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ApplicationDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RecommandFrom = table.Column<DateTime>(type: "datetime2", nullable: true),
                    RecommandTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    ApprovedForm = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_EmployeeLeaveApplication", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeLeaveApplicationSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeLeaveApplicationSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassGroupId = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_EmployeeLeaveApplicationSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeePayScale",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    PayScaleNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeGradeId = table.Column<byte>(type: "tinyint", nullable: false),
                    PayableTypeId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BasicSalaryStartAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BasicSalaryMaximumAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CreatedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    UpdatedBy = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_EmployeePayScale", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeProvidentFund",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeProvidentFundNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProvidentFundSettingId = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InstituteAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ApplicableDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeProvidentFund", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeProvidentFundName",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeProvidentFundNameNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProvidentFundName = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_EmployeeProvidentFundName", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeProvidentFundSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeProvidentFundSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProvidentFundNameId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    IsBasicSalary = table.Column<bool>(type: "bit", nullable: false),
                    SalaryRangeFrom = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    SalaryRangeTo = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    IsPercentage = table.Column<bool>(type: "bit", nullable: false),
                    EmployeeAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    InstituteAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_EmployeeProvidentFundSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeRefPersonDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    ReletionShipId = table.Column<long>(type: "bigint", nullable: false),
                    RefPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfessionId = table.Column<long>(type: "bigint", nullable: false),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CountryId = table.Column<long>(type: "bigint", nullable: false),
                    DistictId = table.Column<long>(type: "bigint", nullable: false),
                    PoliceStationId = table.Column<long>(type: "bigint", nullable: false),
                    PostOffice = table.Column<long>(type: "bigint", nullable: false),
                    PostCode = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoadBlockSector = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HouseVillage = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedBy = table.Column<long>(type: "bigint", nullable: true),
                    UpdatedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EmployeeRefPersonDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSalaryAllowancePayment",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeSalaryAllowancePaymentNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    AllowanceSettingId = table.Column<long>(type: "bigint", nullable: true),
                    IsSalary = table.Column<bool>(type: "bit", nullable: false),
                    VoucherId = table.Column<long>(type: "bigint", nullable: true),
                    ExpenseHeadId = table.Column<long>(type: "bigint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaymentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeSalaryAllowancePayment", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSalaryPayable",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeSalaryPayableNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmployeeId = table.Column<long>(type: "bigint", nullable: false),
                    SalarySettingId = table.Column<long>(type: "bigint", nullable: false),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    ApplicableFor = table.Column<DateTime>(type: "datetime2", nullable: false),
                    AppliedDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PayableAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeSalaryPayable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeSalarySetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeSalarySettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ApplicableTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    EmployeesId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SettingType = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_EmployeeSalarySetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EmployeeType",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    EmployeeTypeNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_EmployeeType", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BiometricInfo");

            migrationBuilder.DropTable(
                name: "Designation");

            migrationBuilder.DropTable(
                name: "Employee");

            migrationBuilder.DropTable(
                name: "EmployeeAcquiredLeave");

            migrationBuilder.DropTable(
                name: "EmployeeAcquiredLeaveName");

            migrationBuilder.DropTable(
                name: "EmployeeAcquiredLeaveSetting");

            migrationBuilder.DropTable(
                name: "EmployeeAddress");

            migrationBuilder.DropTable(
                name: "EmployeeAllowanceName");

            migrationBuilder.DropTable(
                name: "EmployeeAllowancePayable");

            migrationBuilder.DropTable(
                name: "EmployeeAllowanceSetting");

            migrationBuilder.DropTable(
                name: "EmployeeAllowanceSettingDetails");

            migrationBuilder.DropTable(
                name: "EmployeeAttendance");

            migrationBuilder.DropTable(
                name: "EmployeeAttendanceDetails");

            migrationBuilder.DropTable(
                name: "EmployeeAttendanceTimeSchedule");

            migrationBuilder.DropTable(
                name: "EmployeeAvailedLeave");

            migrationBuilder.DropTable(
                name: "EmployeeBasicInfo");

            migrationBuilder.DropTable(
                name: "EmployeeDocument");

            migrationBuilder.DropTable(
                name: "EmployeeEduQual");

            migrationBuilder.DropTable(
                name: "EmployeeLeaveApplication");

            migrationBuilder.DropTable(
                name: "EmployeeLeaveApplicationSetting");

            migrationBuilder.DropTable(
                name: "EmployeePayScale");

            migrationBuilder.DropTable(
                name: "EmployeeProvidentFund");

            migrationBuilder.DropTable(
                name: "EmployeeProvidentFundName");

            migrationBuilder.DropTable(
                name: "EmployeeProvidentFundSetting");

            migrationBuilder.DropTable(
                name: "EmployeeRefPersonDetails");

            migrationBuilder.DropTable(
                name: "EmployeeSalaryAllowancePayment");

            migrationBuilder.DropTable(
                name: "EmployeeSalaryPayable");

            migrationBuilder.DropTable(
                name: "EmployeeSalarySetting");

            migrationBuilder.DropTable(
                name: "EmployeeType");
        }
    }
}
