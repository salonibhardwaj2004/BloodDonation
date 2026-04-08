using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BloodDonation.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class UpdateBloodRequestFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "IsCompleted",
                table: "BloodRequests");

            migrationBuilder.RenameColumn(
                name: "UrgencyLevel",
                table: "BloodRequests",
                newName: "Status");

            migrationBuilder.RenameColumn(
                name: "PatientId",
                table: "BloodRequests",
                newName: "UserId");

            migrationBuilder.AddColumn<string>(
                name: "HospitalName",
                table: "BloodRequests",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateTime>(
                name: "RequiredDate",
                table: "BloodRequests",
                type: "datetime2",
                nullable: false,
                defaultValue: new DateTime(1, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified));

            migrationBuilder.CreateIndex(
                name: "IX_BloodRequests_UserId",
                table: "BloodRequests",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_BloodRequests_Users_UserId",
                table: "BloodRequests",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_BloodRequests_Users_UserId",
                table: "BloodRequests");

            migrationBuilder.DropIndex(
                name: "IX_BloodRequests_UserId",
                table: "BloodRequests");

            migrationBuilder.DropColumn(
                name: "HospitalName",
                table: "BloodRequests");

            migrationBuilder.DropColumn(
                name: "RequiredDate",
                table: "BloodRequests");

            migrationBuilder.RenameColumn(
                name: "UserId",
                table: "BloodRequests",
                newName: "PatientId");

            migrationBuilder.RenameColumn(
                name: "Status",
                table: "BloodRequests",
                newName: "UrgencyLevel");

            migrationBuilder.AddColumn<bool>(
                name: "IsCompleted",
                table: "BloodRequests",
                type: "bit",
                nullable: false,
                defaultValue: false);
        }
    }
}
