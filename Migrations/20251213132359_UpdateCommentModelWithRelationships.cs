using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TravelAgencyApp.Migrations
{
    /// <inheritdoc />
    public partial class UpdateCommentModelWithRelationships : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "TouristOffers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "TouristOffers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "TouristOffers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Comments",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AddColumn<int>(
                name: "TouristOfferId",
                table: "Comments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "UserId",
                table: "Comments",
                type: "int",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comments_TouristOfferId",
                table: "Comments",
                column: "TouristOfferId");

            migrationBuilder.CreateIndex(
                name: "IX_Comments_UserId",
                table: "Comments",
                column: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_TouristOffers_TouristOfferId",
                table: "Comments",
                column: "TouristOfferId",
                principalTable: "TouristOffers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comments_TouristOffers_TouristOfferId",
                table: "Comments");

            migrationBuilder.DropForeignKey(
                name: "FK_Comments_Users_UserId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_TouristOfferId",
                table: "Comments");

            migrationBuilder.DropIndex(
                name: "IX_Comments_UserId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "TouristOfferId",
                table: "Comments");

            migrationBuilder.DropColumn(
                name: "UserId",
                table: "Comments");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Comments",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.InsertData(
                table: "TouristOffers",
                columns: new[] { "Id", "CreatedAt", "Description", "Destination", "EndDate", "Image", "IsActive", "Price", "Program", "StartDate", "Title" },
                values: new object[,]
                {
                    { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Découvrez la ville de l'amour avec ses monuments emblématiques.", "Paris, France", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/paris.jpg", true, 499.99m, "Jour 1: Arrivée à Paris\n- Check-in à l'hôtel\n- Visite de la Tour Eiffel\n\nJour 2: Exploration de Paris\n- Musée du Louvre\n- Cathédrale Notre-Dame\n- Croisière sur la Seine\n\nJour 3: Versailles\n- Château de Versailles\n- Retour à Paris\n- Dîner de clôture", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "Paris City Break" },
                    { 2, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Immergez-vous dans l'atmosphère envoûtante de Marrakech.", "Marrakech, Maroc", new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/marrakech.jpg", true, 399.99m, "Jour 1: Arrivée à Marrakech\n- Check-in au Riad\n- Place Jemaa el-Fnaa\n- Souks de Marrakech\n\nJour 2: Découverte de la ville\n- Musée de Marrakech\n- Bahia Palace\n- Saadian Tombs\n\nJour 3: Excursion\n- Jardin Majorelle\n- Visite d'une coopérative\n- Retour et détente", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Séjour à Marrakech" },
                    { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Explorez les trésors de l'ancienne Constantinople.", "Istanbul, Turquie", new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/istanbul.jpg", true, 599.99m, "Jour 1: Arrivée à Istanbul\n- Check-in à l'hôtel\n- Mosquée Bleue\n- Basilique Sainte-Sophie\n\nJour 2: Exploration historique\n- Hippodrome\n- Citerne Basilique\n- Grand Bazar\n\nJour 3: Côté asiatique\n- Tour de Galata\n- Bosphore en bateau\n- Retour", new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Escapade à Istanbul" }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedAt", "Email", "IsActive", "Name", "Password", "ProfilePicture", "Role" },
                values: new object[] { 1, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "admin@travelagency.com", true, "Admin User", "admin123", null, "Admin" });
        }
    }
}
