using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BoardOfDirector.Migrations
{
    public partial class init : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "MemberDesignation",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    MemberDesignationNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DesignationName = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_MemberDesignation", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SyndicateBoardSession",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SyndicateBoardSessionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    SessionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_SyndicateBoardSession", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SyndicateElection",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SyndicateElectionNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ElectionName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ElectionDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    VotingTimeFrom = table.Column<TimeSpan>(type: "time", nullable: false),
                    VotingTimeTo = table.Column<TimeSpan>(type: "time", nullable: false),
                    FinalVoterListPublicationDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    StartDateOfNominationSubmission = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDateOfNominationSubmission = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastDateOfNominationWithdraw = table.Column<DateTime>(type: "datetime2", nullable: false),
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
                    table.PrimaryKey("PK_SyndicateElection", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SyndicateMeeting",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SyndicateMeetingNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    CallDate = table.Column<DateTime>(type: "datetime2", nullable: true),
                    MeetingDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MeetingTime = table.Column<TimeSpan>(type: "time", nullable: false),
                    MeetingLocation = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NotifiedMember = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    AgendaWithDecision = table.Column<string>(type: "nvarchar(max)", nullable: true),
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
                    table.PrimaryKey("PK_SyndicateMeeting", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SyndicateMember",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SyndicateMemberNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    IsInternalMember = table.Column<bool>(type: "bit", nullable: false),
                    MemberName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MemberNominationId = table.Column<long>(type: "bigint", nullable: true),
                    ApplyingDesignationId = table.Column<long>(type: "bigint", nullable: false),
                    ApplyingSessionId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_SyndicateMember", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "SyndicateMemberDetails",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false),
                    SyndicateMemberDetailsNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Name = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FathersName = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    MobileNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EducationalQualification = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Height = table.Column<float>(type: "real", nullable: false),
                    BloodGroupId = table.Column<byte>(type: "tinyint", nullable: false),
                    GenderId = table.Column<byte>(type: "tinyint", nullable: false),
                    ReligionId = table.Column<byte>(type: "tinyint", nullable: false),
                    PassportNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalIdNo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    NationalityId = table.Column<long>(type: "bigint", nullable: false),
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
                    table.PrimaryKey("PK_SyndicateMemberDetails", x => x.Id);
                });
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "MemberDesignation");

            migrationBuilder.DropTable(
                name: "SyndicateBoardSession");

            migrationBuilder.DropTable(
                name: "SyndicateElection");

            migrationBuilder.DropTable(
                name: "SyndicateMeeting");

            migrationBuilder.DropTable(
                name: "SyndicateMember");

            migrationBuilder.DropTable(
                name: "SyndicateMemberDetails");
        }
    }
}
