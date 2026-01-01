using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TravelAgencyApp.Migrations
{
    /// <inheritdoc />
    public partial class AddCommentsTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Reservations_ReservationId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_TouristOffers_TouristOfferId",
                table: "Reservations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Users_UserId",
                table: "Reservations");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TouristOffers",
                type: "bit",
                nullable: false,
                defaultValue: true,
                oldClrType: typeof(bool),
                oldType: "bit");

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "TouristOffers",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReservationDate",
                table: "Reservations",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PaymentDate",
                table: "Payments",
                type: "datetime2",
                nullable: false,
                defaultValueSql: "GETDATE()",
                oldClrType: typeof(DateTime),
                oldType: "datetime2");

            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                table: "Payments",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AuthorName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    AuthorEmail = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Content = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false, defaultValueSql: "GETDATE()"),
                    IsActive = table.Column<bool>(type: "bit", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                });

            migrationBuilder.UpdateData(
                table: "TouristOffers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "EndDate", "Price", "Program", "StartDate" },
                values: new object[] { "Découvrez la ville de l'amour avec ses monuments emblématiques.", new DateTime(2025, 1, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), 499.99m, "Jour 1: Arrivée à Paris\n- Check-in à l'hôtel\n- Visite de la Tour Eiffel\n\nJour 2: Exploration de Paris\n- Musée du Louvre\n- Cathédrale Notre-Dame\n- Croisière sur la Seine\n\nJour 3: Versailles\n- Château de Versailles\n- Retour à Paris\n- Dîner de clôture", new DateTime(2025, 1, 11, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "TouristOffers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Destination", "EndDate", "Image", "Price", "Program", "StartDate", "Title" },
                values: new object[] { "Immergez-vous dans l'atmosphère envoûtante de Marrakech.", "Marrakech, Maroc", new DateTime(2025, 1, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/marrakech.jpg", 399.99m, "Jour 1: Arrivée à Marrakech\n- Check-in au Riad\n- Place Jemaa el-Fnaa\n- Souks de Marrakech\n\nJour 2: Découverte de la ville\n- Musée de Marrakech\n- Bahia Palace\n- Saadian Tombs\n\nJour 3: Excursion\n- Jardin Majorelle\n- Visite d'une coopérative\n- Retour et détente", new DateTime(2025, 1, 16, 0, 0, 0, 0, DateTimeKind.Unspecified), "Séjour à Marrakech" });

            migrationBuilder.InsertData(
                table: "TouristOffers",
                columns: new[] { "Id", "CreatedAt", "Description", "Destination", "EndDate", "Image", "IsActive", "Price", "Program", "StartDate", "Title" },
                values: new object[] { 3, new DateTime(2025, 1, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "Explorez les trésors de l'ancienne Constantinople.", "Istanbul, Turquie", new DateTime(2025, 1, 24, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/istanbul.jpg", true, 599.99m, "Jour 1: Arrivée à Istanbul\n- Check-in à l'hôtel\n- Mosquée Bleue\n- Basilique Sainte-Sophie\n\nJour 2: Exploration historique\n- Hippodrome\n- Citerne Basilique\n- Grand Bazar\n\nJour 3: Côté asiatique\n- Tour de Galata\n- Bosphore en bateau\n- Retour", new DateTime(2025, 1, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "Escapade à Istanbul" });

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Reservations_ReservationId",
                table: "Payments",
                column: "ReservationId",
                principalTable: "Reservations",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_TouristOffers_TouristOfferId",
                table: "Reservations",
                column: "TouristOfferId",
                principalTable: "TouristOffers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Users_UserId",
                table: "Reservations",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Reservations_ReservationId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_TouristOffers_TouristOfferId",
                table: "Reservations");

            migrationBuilder.DropForeignKey(
                name: "FK_Reservations_Users_UserId",
                table: "Reservations");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DeleteData(
                table: "TouristOffers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "Payments");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "Users",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "Users",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<bool>(
                name: "IsActive",
                table: "TouristOffers",
                type: "bit",
                nullable: false,
                oldClrType: typeof(bool),
                oldType: "bit",
                oldDefaultValue: true);

            migrationBuilder.AlterColumn<DateTime>(
                name: "CreatedAt",
                table: "TouristOffers",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "ReservationDate",
                table: "Reservations",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.AlterColumn<DateTime>(
                name: "PaymentDate",
                table: "Payments",
                type: "datetime2",
                nullable: false,
                oldClrType: typeof(DateTime),
                oldType: "datetime2",
                oldDefaultValueSql: "GETDATE()");

            migrationBuilder.UpdateData(
                table: "TouristOffers",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Description", "EndDate", "Price", "Program", "StartDate" },
                values: new object[] { "Explore the beautiful city of Paris with guided tours and luxury accommodations.", new DateTime(2025, 12, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), 1200.00m, "", new DateTime(2025, 12, 1, 0, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "TouristOffers",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Description", "Destination", "EndDate", "Image", "Price", "Program", "StartDate", "Title" },
                values: new object[] { "Relax on pristine beaches and experience the rich culture of Bali.", "Bali, Indonesia", new DateTime(2025, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), "/images/bali.jpg", 1800.00m, "", new DateTime(2025, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Beach Paradise in Bali" });

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Reservations_ReservationId",
                table: "Payments",
                column: "ReservationId",
                principalTable: "Reservations",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_TouristOffers_TouristOfferId",
                table: "Reservations",
                column: "TouristOfferId",
                principalTable: "TouristOffers",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Reservations_Users_UserId",
                table: "Reservations",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id");
        }
    }
}
