using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Initialization.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "InitialValue",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    InitialValueNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InitialValueType = table.Column<byte>(type: "tinyint", nullable: false),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: true),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_InitialValue", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InitialValueDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    InitialValueId = table.Column<long>(type: "bigint", nullable: false),
                    PersonId = table.Column<long>(type: "bigint", nullable: false),
                    PersonType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RecieveAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    DocumentName = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_InitialValueDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "InitialValueTransaction",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    InitialValueTransactionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransactionNoUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    InitialValueType = table.Column<byte>(type: "tinyint", nullable: false),
                    TransactionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PersonId = table.Column<long>(type: "bigint", nullable: false),
                    PersonType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ClassSettingId = table.Column<long>(type: "bigint", nullable: true),
                    PaidAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    RecieveAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    CollectionModeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Instrument = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_InitialValueTransaction", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "InitialValue");

            migrationBuilder.DropTable(
                name: "InitialValueDetails");

            migrationBuilder.DropTable(
                name: "InitialValueTransaction");
        }
    }
}
