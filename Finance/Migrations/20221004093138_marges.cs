using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Finance.Migrations
{
    public partial class marges : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BankAccount",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BankAccountNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BranchName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AccountType = table.Column<byte>(type: "tinyint", nullable: false),
                    TransectionType = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_BankAccount", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "BankTransfer",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    BankTransferNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BankAccountId = table.Column<long>(type: "bigint", nullable: false),
                    Deposit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Withdraw = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    TransectionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransferFromForm = table.Column<byte>(type: "tinyint", nullable: true),
                    PaymentDocument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RequestBy = table.Column<long>(type: "bigint", nullable: true),
                    RequestDate = table.Column<DateTime>(type: "datetime2", nullable: true),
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
                    table.PrimaryKey("PK_BankTransfer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseHead",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExpenseHeadNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpenseTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    ParentId = table.Column<long>(type: "bigint", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExpenseHead", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExpenseVoucher",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExpenseVoucherNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    VoucherName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpenseTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    VoucherNoUser = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    ItemOfQty = table.Column<int>(type: "int", nullable: true),
                    PaymentModeId = table.Column<byte>(type: "tinyint", nullable: true),
                    ExpenseDocument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ResponsibleId = table.Column<long>(type: "bigint", nullable: false),
                    ExpenseDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Instrument = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExpenseVoucher", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalPerson",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExternalPersonNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FathersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RelationshipId = table.Column<long>(type: "bigint", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ExternalPerson", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ExternalTransfer",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ExternalTransferNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExternalPersonId = table.Column<long>(type: "bigint", nullable: false),
                    ExternalTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Received = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Paid = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    PaymentDocument = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransferFrom = table.Column<byte>(type: "tinyint", nullable: true),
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
                    table.PrimaryKey("PK_ExternalTransfer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FixedExpense",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FixedExpenseNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ExpenseHeadId = table.Column<long>(type: "bigint", nullable: false),
                    VoucherId = table.Column<long>(type: "bigint", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    ResponsibleId = table.Column<long>(type: "bigint", nullable: false),
                    FixedExpenseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_FixedExpense", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FixedExpensePayable",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FixedExpensePayableNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpenseHeadId = table.Column<long>(type: "bigint", nullable: false),
                    PayableTypeId = table.Column<long>(type: "bigint", nullable: false),
                    FixedExpenseSettingId = table.Column<long>(type: "bigint", nullable: false),
                    ServiceProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ExpenseAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_FixedExpensePayable", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "FixedExpenseSetting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    FixedExpenseSettingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PayableType = table.Column<byte>(type: "tinyint", nullable: false),
                    ServiceProviderId = table.Column<long>(type: "bigint", nullable: false),
                    ExpenseHeadId = table.Column<long>(type: "bigint", nullable: false),
                    ValidFrom = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ValidTo = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_FixedExpenseSetting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "GeneralExpense",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    GeneralExpenseNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ExpenseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpenseHeadId = table.Column<long>(type: "bigint", nullable: false),
                    IsStockItem = table.Column<bool>(type: "bit", nullable: false),
                    ItemName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Rate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Qty = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_GeneralExpense", x => x.Id);
                });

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

            migrationBuilder.CreateTable(
                name: "InternalTransfer",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    InternalTransferNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransferDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SentBy = table.Column<long>(type: "bigint", nullable: true),
                    SentTo = table.Column<long>(type: "bigint", nullable: false),
                    SentDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_InternalTransfer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MobileBankingAccount",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    MobileBankingAccountNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileBankingAccName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileBankingMobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileBankingType = table.Column<byte>(type: "tinyint", nullable: false),
                    MobileBankingAccType = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_MobileBankingAccount", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "MobileBankingTransfer",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    MobileBankingTransferNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileBankingAccId = table.Column<long>(type: "bigint", nullable: false),
                    TransectionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TransectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    TransferFrom = table.Column<byte>(type: "tinyint", nullable: true),
                    Deposit = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    Withdraw = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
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
                    table.PrimaryKey("PK_MobileBankingTransfer", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PurchasedGoodsDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    PurchasedGoodsId = table.Column<long>(type: "bigint", nullable: false),
                    ProductId = table.Column<long>(type: "bigint", nullable: false),
                    ProductRate = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Sku = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SerialNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StabilityFromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StabilityToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PurchasedGoodsDetails", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "PurchaseGood",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    PurchaseGoodNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PurchaseDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ExpenseHeadId = table.Column<long>(type: "bigint", nullable: false),
                    VoucherId = table.Column<long>(type: "bigint", nullable: true),
                    Note = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ItemQty = table.Column<int>(type: "int", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Amount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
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
                    table.PrimaryKey("PK_PurchaseGood", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "ServiceProviders",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    ServiceProvidersNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ServiceProviderName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BusinessInformation = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_ServiceProviders", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "StockProduct",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    StockProductNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProductName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AttributeAndValue = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Brand = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Unit = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StockProductType = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_StockProduct", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SupplierCompany",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    CompanyName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    OwnerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SupplierCompanyNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TradeLicenseNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPersonName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ContactPersonMobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_SupplierCompany", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BankAccount");

            migrationBuilder.DropTable(
                name: "BankTransfer");

            migrationBuilder.DropTable(
                name: "ExpenseHead");

            migrationBuilder.DropTable(
                name: "ExpenseVoucher");

            migrationBuilder.DropTable(
                name: "ExternalPerson");

            migrationBuilder.DropTable(
                name: "ExternalTransfer");

            migrationBuilder.DropTable(
                name: "FixedExpense");

            migrationBuilder.DropTable(
                name: "FixedExpensePayable");

            migrationBuilder.DropTable(
                name: "FixedExpenseSetting");

            migrationBuilder.DropTable(
                name: "GeneralExpense");

            migrationBuilder.DropTable(
                name: "InitialValue");

            migrationBuilder.DropTable(
                name: "InitialValueDetails");

            migrationBuilder.DropTable(
                name: "InitialValueTransaction");

            migrationBuilder.DropTable(
                name: "InternalTransfer");

            migrationBuilder.DropTable(
                name: "MobileBankingAccount");

            migrationBuilder.DropTable(
                name: "MobileBankingTransfer");

            migrationBuilder.DropTable(
                name: "PurchasedGoodsDetails");

            migrationBuilder.DropTable(
                name: "PurchaseGood");

            migrationBuilder.DropTable(
                name: "ServiceProviders");

            migrationBuilder.DropTable(
                name: "StockProduct");

            migrationBuilder.DropTable(
                name: "SupplierCompany");
        }
    }
}
