using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hotel.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HotelAgent",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HotelAgentNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AgentName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NIDNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    PassportNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fax = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ProfessionId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_HotelAgent", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelCheckInCheckOutHistory",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HotelReservationId = table.Column<long>(type: "bigint", nullable: false),
                    HotelRoomId = table.Column<long>(type: "bigint", nullable: false),
                    CheckInDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ChaeckInTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    CheckOutDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    CheckOutTime = table.Column<TimeSpan>(type: "time", nullable: true),
                    HotelTravelerDetailsId = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelCheckInCheckOutHistory", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelFloor",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HotelFloorNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotelFloorName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotelId = table.Column<long>(type: "bigint", nullable: false),
                    FloorSize = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalRoom = table.Column<byte>(type: "tinyint", nullable: false),
                    TotalSeat = table.Column<byte>(type: "tinyint", nullable: false),
                    TotalWashRoom = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_HotelFloor", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelName",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HotelNameNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotelTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    Location = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Phone = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Mobile = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotLineNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    WebAddress = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalFloor = table.Column<byte>(type: "tinyint", nullable: false),
                    TotalRoom = table.Column<byte>(type: "tinyint", nullable: false),
                    TotalSeat = table.Column<byte>(type: "tinyint", nullable: false),
                    TotalWashRoom = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_HotelName", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelReservation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HotelReservationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BookingRefNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ReservationFromDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReservationFromTime = table.Column<byte>(type: "tinyint", nullable: false),
                    ReservationToDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ReservationToTime = table.Column<byte>(type: "tinyint", nullable: false),
                    AgentId = table.Column<long>(type: "bigint", nullable: false),
                    TravelerQty = table.Column<byte>(type: "tinyint", nullable: false),
                    RoomDetails = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    DiscountAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    VATAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: true),
                    GrandTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BookingModeId = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_HotelReservation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelRoom",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HotelRoomNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotelRoomName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    RoomTypeId = table.Column<byte>(type: "tinyint", nullable: false),
                    HotelId = table.Column<long>(type: "bigint", nullable: false),
                    FloorId = table.Column<long>(type: "bigint", nullable: false),
                    RoomSize = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    TotalSeat = table.Column<byte>(type: "tinyint", nullable: false),
                    TotalWashRoom = table.Column<byte>(type: "tinyint", nullable: false),
                    HelpNumber = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NumberOfWindow = table.Column<byte>(type: "tinyint", nullable: false),
                    TravelerId = table.Column<byte[]>(type: "varbinary(max)", nullable: true),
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
                    table.PrimaryKey("PK_HotelRoom", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelSeat",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    HotelSeatNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotelSeatName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    HotelId = table.Column<long>(type: "bigint", nullable: false),
                    FloorId = table.Column<long>(type: "bigint", nullable: false),
                    RoomId = table.Column<long>(type: "bigint", nullable: false),
                    BedTypeId = table.Column<byte>(type: "tinyint", nullable: false),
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
                    table.PrimaryKey("PK_HotelSeat", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "HotelTravelerDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HotelReservationId = table.Column<long>(type: "bigint", nullable: false),
                    eReservationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TravelerName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    PhoneNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Address = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentType = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DocumentNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<byte>(type: "tinyint", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HotelTravelerDetails", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HotelAgent");

            migrationBuilder.DropTable(
                name: "HotelCheckInCheckOutHistory");

            migrationBuilder.DropTable(
                name: "HotelFloor");

            migrationBuilder.DropTable(
                name: "HotelName");

            migrationBuilder.DropTable(
                name: "HotelReservation");

            migrationBuilder.DropTable(
                name: "HotelRoom");

            migrationBuilder.DropTable(
                name: "HotelSeat");

            migrationBuilder.DropTable(
                name: "HotelTravelerDetails");
        }
    }
}
