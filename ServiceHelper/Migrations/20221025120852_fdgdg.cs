using Microsoft.EntityFrameworkCore.Migrations;

namespace ServiceHelper.Migrations
{
    public partial class fdgdg : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "DesignationId",
                table: "NonEmployee",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "PersonDeatils",
                table: "NonEmployee",
                type: "nvarchar(max)",
                nullable: true);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PersonDeatils",
                table: "NonEmployee");

            migrationBuilder.AlterColumn<long>(
                name: "DesignationId",
                table: "NonEmployee",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
