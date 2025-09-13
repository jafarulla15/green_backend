using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Donation.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DonationCollection",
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
                    table.PrimaryKey("PK_DonationCollection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DonationCollectionDetails",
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
                    table.PrimaryKey("PK_DonationCollectionDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DonationHead",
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
                    table.PrimaryKey("PK_DonationHead", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DonationPayable",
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
                    table.PrimaryKey("PK_DonationPayable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DonationSetting",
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
                    table.PrimaryKey("PK_DonationSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Donor",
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
                    table.PrimaryKey("PK_Donor", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DonationCollection");

            migrationBuilder.DropTable(
                name: "DonationCollectionDetails");

            migrationBuilder.DropTable(
                name: "DonationHead");

            migrationBuilder.DropTable(
                name: "DonationPayable");

            migrationBuilder.DropTable(
                name: "DonationSetting");

            migrationBuilder.DropTable(
                name: "Donor");
        }
    }
}
