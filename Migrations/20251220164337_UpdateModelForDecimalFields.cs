using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TravelAgencyApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateModelForDecimalFields : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "TouristOfferId",
                table: "Comments",
                type: "int",
                nullable: true);

            migrationBuilder.InsertData(
                table: "Reservations",
                columns: new[] { "Id", "NumberOfPeople", "ReservationDate", "Status", "TouristOfferId", "UserId" },
                values: new object[,]
                {
                    { 1, 2, new DateTime(2024, 8, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Confirmée", 1, 1 },
                    { 2, 1, new DateTime(2024, 9, 6, 0, 0, 0, 0, DateTimeKind.Unspecified), "Confirmée", 2, 1 },
                    { 3, 3, new DateTime(2024, 10, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Confirmée", 3, 1 },
                    { 4, 1, new DateTime(2024, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Confirmée", 1, 1 },
                    { 5, 2, new DateTime(2024, 12, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Confirmée", 2, 1 },
                    { 6, 1, new DateTime(2024, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "Confirmée", 3, 1 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TouristOfferId",
                table: "Comments",
                column: "TouristOfferId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_TouristOffers_TouristOfferId",
                table: "Comments",
                column: "TouristOfferId",
                principalTable: "TouristOffers",
                principalColumn: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_TouristOffers_TouristOfferId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_TouristOfferId",
                table: "Comments");

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Reservations",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DropColumn(
                name: "TouristOfferId",
                table: "Comments");
        }
    }
}
