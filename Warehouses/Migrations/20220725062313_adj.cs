using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Warehouses.Migrations
{
    public partial class adj : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ApprovedBy",
                table: "WarehouseAdjustment");

            migrationBuilder.DropColumn(
                name: "RequestBy",
                table: "WarehouseAdjustment");

            migrationBuilder.RenameColumn(
                name: "WarehouseIdto",
                table: "WarehouseTransfer",
                newName: "WarehouseIdTo");

            migrationBuilder.RenameColumn(
                name: "WarehouseIdfrom",
                table: "WarehouseTransfer",
                newName: "WarehouseIdFrom");

            migrationBuilder.RenameColumn(
                name: "WareHouseId",
                table: "WarehouseAdjustment",
                newName: "WarehouseId");

            migrationBuilder.RenameColumn(
                name: "AdjustmentNo",
                table: "WarehouseAdjustment",
                newName: "WarehouseAdjustmentNo");

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                table: "WarehouseTransfer",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);

            migrationBuilder.AddColumn<byte>(
                name: "Status",
                table: "WarehouseAdjustment",
                type: "tinyint",
                nullable: false,
                defaultValue: (byte)0);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Status",
                table: "WarehouseTransfer");

            migrationBuilder.DropColumn(
                name: "Status",
                table: "WarehouseAdjustment");

            migrationBuilder.RenameColumn(
                name: "WarehouseIdTo",
                table: "WarehouseTransfer",
                newName: "WarehouseIdto");

            migrationBuilder.RenameColumn(
                name: "WarehouseIdFrom",
                table: "WarehouseTransfer",
                newName: "WarehouseIdfrom");

            migrationBuilder.RenameColumn(
                name: "WarehouseId",
                table: "WarehouseAdjustment",
                newName: "WareHouseId");

            migrationBuilder.RenameColumn(
                name: "WarehouseAdjustmentNo",
                table: "WarehouseAdjustment",
                newName: "AdjustmentNo");

            migrationBuilder.AddColumn<long>(
                name: "ApprovedBy",
                table: "WarehouseAdjustment",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);

            migrationBuilder.AddColumn<long>(
                name: "RequestBy",
                table: "WarehouseAdjustment",
                type: "bigint",
                nullable: false,
                defaultValue: 0L);
        }
    }
}
