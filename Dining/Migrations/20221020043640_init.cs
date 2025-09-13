using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dining.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "DiningBill",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningBillNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BillMonth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MealRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    AppliedDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_DiningBill", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningBillCollection",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningBillCollectionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BoarderId = table.Column<long>(type: "bigint", nullable: false),
                    PaymentModeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Instrument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CollectionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CollectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_DiningBillCollection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningBillDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningBillId = table.Column<long>(type: "bigint", nullable: false),
                    BoarderId = table.Column<long>(type: "bigint", nullable: false),
                    MealAccounts = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalMeal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalBill = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiningBillDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningBoarder",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningBoarderNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BoarderTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    DiningBoarderId = table.Column<long>(type: "bigint", nullable: true),
                    BoarderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_DiningBoarder", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningBoarderExternal",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningBoarderExternalNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FathersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AboutBorder = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_DiningBoarderExternal", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningExpense",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningExpenseNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpenseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpenseHeadId = table.Column<long>(type: "bigint", nullable: false),
                    IsStockProduct = table.Column<bool>(type: "bit", nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(16,3)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponsibleId = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false),
                    VoucherId = table.Column<long>(type: "bigint", nullable: true),
                    InstituteId = table.Column<long>(type: "bigint", nullable: false),
                    CampusId = table.Column<long>(type: "bigint", nullable: false),
                    FacultyId = table.Column<long>(type: "bigint", nullable: true),
                    DepartmentId = table.Column<long>(type: "bigint", nullable: true),
                    ActionHistory = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    UpdatedHistory = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiningExpense", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningMeal",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningMealNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DiningMealNumberId = table.Column<byte>(type: "tinyint", nullable: false),
                    MealName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MealSequence = table.Column<int>(type: "int", nullable: false),
                    MealKey = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MealSize = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    MealTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    MealRate = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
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
                    table.PrimaryKey("PK_DiningMeal", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningMealAttendance",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningMealAttendanceNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MealDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    BoarderWithTakenMeal = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_DiningMealAttendance", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningMealManage",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningMealManageNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Boarders = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Meals = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_DiningMealManage", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningStockAdjustment",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningStockAdjustmentNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AdjustmentForMonth = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_DiningStockAdjustment", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningStockAdjustmentDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningStockAdjustmentId = table.Column<long>(type: "bigint", nullable: false),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    RemainingQty = table.Column<decimal>(type: "decimal(16,3)", nullable: false),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DiningStockAdjustmentDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "DiningStockManage",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    DiningStockManageNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StockForMonth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    StockQty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_DiningStockManage", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DiningBill");

            migrationBuilder.DropTable(
                name: "DiningBillCollection");

            migrationBuilder.DropTable(
                name: "DiningBillDetails");

            migrationBuilder.DropTable(
                name: "DiningBoarder");

            migrationBuilder.DropTable(
                name: "DiningBoarderExternal");

            migrationBuilder.DropTable(
                name: "DiningExpense");

            migrationBuilder.DropTable(
                name: "DiningMeal");

            migrationBuilder.DropTable(
                name: "DiningMealAttendance");

            migrationBuilder.DropTable(
                name: "DiningMealManage");

            migrationBuilder.DropTable(
                name: "DiningStockAdjustment");

            migrationBuilder.DropTable(
                name: "DiningStockAdjustmentDetails");

            migrationBuilder.DropTable(
                name: "DiningStockManage");
        }
    }
}
