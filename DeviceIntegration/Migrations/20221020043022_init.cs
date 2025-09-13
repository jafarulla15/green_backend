using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DeviceIntegration.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BiometricDevice",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BiometricDeviceNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviceType = table.Column<byte>(type: "tinyint", nullable: false),
                    DeviceMenufacturer = table.Column<byte>(type: "tinyint", nullable: false),
                    DeviceModel = table.Column<int>(type: "int", nullable: false),
                    DeviceIPAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DevicePort = table.Column<int>(type: "int", nullable: false),
                    MachineNumber = table.Column<int>(type: "int", nullable: false),
                    CommunicationKey = table.Column<int>(type: "int", nullable: false),
                    DeviceName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviceFeature = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_BiometricDevice", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BiometricDeviceCommunication",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BiometricDeviceCommunicationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DeviceDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BiometricInfoId = table.Column<long>(type: "bigint", nullable: false),
                    FeatureSent = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IndexSent = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_BiometricDeviceCommunication", x => x.Id);
                });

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
                name: "BiometricInfoDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BiometricInfoId = table.Column<long>(type: "bigint", nullable: false),
                    FingerIndex = table.Column<byte>(type: "tinyint", nullable: false),
                    TempData = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BiometricInfoDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BiometricLog",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BiometricLogNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BiometricDeviceId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttendentId = table.Column<long>(type: "bigint", nullable: false),
                    LogDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BiometricType = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_BiometricLog", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BiometricDevice");

            migrationBuilder.DropTable(
                name: "BiometricDeviceCommunication");

            migrationBuilder.DropTable(
                name: "BiometricInfo");

            migrationBuilder.DropTable(
                name: "BiometricInfoDetails");

            migrationBuilder.DropTable(
                name: "BiometricLog");
        }
    }
}
