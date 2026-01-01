using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace TravelAgencyApp.Migrations
{
    /// <inheritdoc />
    public partial class AddProfilePictureToUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Comments",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.AddColumn<string>(
                name: "ProfilePicture",
                table: "Users",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "ProfilePicture",
                value: null);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ProfilePicture",
                table: "Users");

            migrationBuilder.InsertData(
                table: "Comments",
                columns: new[] { "Id", "AuthorEmail", "AuthorName", "Content", "CreatedAt", "IsActive" },
                values: new object[,]
                {
                    { 1, "marie.dubois@example.com", "Marie Dubois", "Un voyage inoubliable ! L'organisation était parfaite et les guides très professionnels. Je recommande vivement cette agence.", new DateTime(2024, 12, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 2, "jean.martin@example.com", "Jean Martin", "Service impeccable du début à la fin. Les destinations étaient magnifiques et bien organisées. Je referai confiance sans hésiter.", new DateTime(2024, 12, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 3, "sophie.lambert@example.com", "Sophie Lambert", "Une expérience exceptionnelle ! Les logements étaient confortables et les excursions parfaitement adaptées à nos attentes.", new DateTime(2024, 12, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 4, "pierre.rocher@example.com", "Pierre Rocher", "Voyage parfaitement organisé, avec des surprises agréables. L'équipe d'accompagnement était très attentionnée.", new DateTime(2024, 12, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 5, "claire.moreau@example.com", "Claire Moreau", "Je suis conquise par la qualité de vos services. Chaque détail avait été pensé pour notre confort et notre sécurité.", new DateTime(2024, 12, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 6, "thomas.bernard@example.com", "Thomas Bernard", "Merci pour ce merveilleux séjour. Tout était parfait, de la réservation jusqu'au retour. À refaire absolument !", new DateTime(2024, 12, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 7, "emilie.petit@example.com", "Émilie Petit", "Une organisation irréprochable et des prestations de très haute qualité. Je n'ai rien à redire, tout était parfait.", new DateTime(2024, 11, 27, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 8, "luc.dubois@example.com", "Luc Dubois", "Les paysages étaient magnifiques et l'accompagnement toujours disponible. Un grand merci à toute l'équipe.", new DateTime(2024, 11, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 9, "camille.renault@example.com", "Camille Renault", "Un voyage de rêve grâce à votre agence. Les surprises locales ont été un vrai bonheur. Je recommande fortement !", new DateTime(2024, 11, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 10, "antoine.leroy@example.com", "Antoine Leroy", "Service client exemplaire et organisation sans faille. Chaque moment du voyage a été une réussite.", new DateTime(2024, 11, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 11, "julie.marchand@example.com", "Julie Marchand", "Un séjour parfaitement adapté à nos attentes. Les guides étaient passionnants et très compétents.", new DateTime(2024, 11, 7, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 12, "nicolas.fournier@example.com", "Nicolas Fournier", "Merci pour cette belle découverte. L'itinéraire était bien conçu et les prestations de qualité.", new DateTime(2024, 11, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 13, "manon.girard@example.com", "Manon Girard", "Une expérience inoubliable ! L'agence a su comprendre nos envies et créer un voyage sur mesure.", new DateTime(2024, 10, 28, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 14, "hugo.blanc@example.com", "Hugo Blanc", "Tout était parfaitement organisé, avec des moments de détente et d'évasion. Un grand bravo !", new DateTime(2024, 10, 23, 0, 0, 0, 0, DateTimeKind.Unspecified), true },
                    { 15, "lea.rousseau@example.com", "Léa Rousseau", "Voyage magique grâce à votre agence. Chaque jour a été une découverte merveilleuse. Merci !", new DateTime(2024, 10, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), true }
                });
        }
    }
}
