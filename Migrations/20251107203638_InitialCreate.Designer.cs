using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using TravelAgencyApp.Data;

#nullable disable

namespace TravelAgencyApp.Migrations
{
    [DbContext(typeof(TravelAgencyContext))]
    [Migration("20251107203638_InitialCreate")]
    partial class InitialCreate
    {
        /// <inheritdoc />
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "9.0.10")
                .HasAnnotation("Relational:MaxIdentifierLength", 128);

            SqlServerModelBuilderExtensions.UseIdentityColumns(modelBuilder);

            modelBuilder.Entity("TravelAgencyApp.Models.Payment", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<decimal>("Amount")
                        .HasColumnType("decimal(18,2)");

                    b.Property<DateTime>("PaymentDate")
                        .HasColumnType("datetime2");

                    b.Property<string>("PaymentMethod")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("nvarchar(50)");

                    b.Property<int>("ReservationId")
                        .HasColumnType("int");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.HasKey("Id");

                    b.HasIndex("ReservationId");

                    b.ToTable("Payments");
                });

            modelBuilder.Entity("TravelAgencyApp.Models.Reservation", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<int>("NumberOfPeople")
                        .HasColumnType("int");

                    b.Property<DateTime>("ReservationDate")
                        .HasColumnType("datetime2");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.Property<int>("TouristOfferId")
                        .HasColumnType("int");

                    b.Property<int>("UserId")
                        .HasColumnType("int");

                    b.HasKey("Id");

                    b.HasIndex("TouristOfferId");

                    b.HasIndex("UserId");

                    b.ToTable("Reservations");
                });

            modelBuilder.Entity("TravelAgencyApp.Models.TouristOffer", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasColumnType("nvarchar(max)");

                    b.Property<string>("Destination")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<DateTime>("EndDate")
                        .HasColumnType("datetime2");

                    b.Property<string>("Image")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("nvarchar(500)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<decimal>("Price")
                        .HasColumnType("decimal(18,2)");

                    b.Property<DateTime>("StartDate")
                        .HasColumnType("datetime2");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("nvarchar(200)");

                    b.HasKey("Id");

                    b.ToTable("TouristOffers");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            CreatedAt = new DateTime(2025, 11, 7, 21, 36, 37, 33, DateTimeKind.Local).AddTicks(7993),
                            Description = "Explore the beautiful city of Paris with guided tours and luxury accommodations.",
                            Destination = "Paris, France",
                            EndDate = new DateTime(2025, 12, 14, 21, 36, 37, 33, DateTimeKind.Local).AddTicks(6633),
                            Image = "/images/paris.jpg",
                            IsActive = true,
                            Price = 1200.00m,
                            StartDate = new DateTime(2025, 12, 7, 21, 36, 37, 33, DateTimeKind.Local).AddTicks(5862),
                            Title = "Paris City Break"
                        },
                        new
                        {
                            Id = 2,
                            CreatedAt = new DateTime(2025, 11, 7, 21, 36, 37, 33, DateTimeKind.Local).AddTicks(9367),
                            Description = "Relax on pristine beaches and experience the rich culture of Bali.",
                            Destination = "Bali, Indonesia",
                            EndDate = new DateTime(2025, 12, 29, 21, 36, 37, 33, DateTimeKind.Local).AddTicks(9361),
                            Image = "/images/bali.jpg",
                            IsActive = true,
                            Price = 1800.00m,
                            StartDate = new DateTime(2025, 12, 22, 21, 36, 37, 33, DateTimeKind.Local).AddTicks(9355),
                            Title = "Beach Paradise in Bali"
                        });
                });

            modelBuilder.Entity("TravelAgencyApp.Models.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int");

                    SqlServerPropertyBuilderExtensions.UseIdentityColumn(b.Property<int>("Id"));

                    b.Property<DateTime>("CreatedAt")
                        .HasColumnType("datetime2");

                    b.Property<string>("Email")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<bool>("IsActive")
                        .HasColumnType("bit");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Password")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("nvarchar(100)");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("nvarchar(20)");

                    b.HasKey("Id");

                    b.ToTable("Users");

                    b.HasData(
                        new
                        {
                            Id = 1,
                            CreatedAt = new DateTime(2025, 11, 7, 21, 36, 37, 30, DateTimeKind.Local).AddTicks(7443),
                            Email = "admin@travelagency.com",
                            IsActive = true,
                            Name = "Admin User",
                            Password = "admin123",
                            Role = "Admin"
                        });
                });

            modelBuilder.Entity("TravelAgencyApp.Models.Payment", b =>
                {
                    b.HasOne("TravelAgencyApp.Models.Reservation", "Reservation")
                        .WithMany("Payments")
                        .HasForeignKey("ReservationId")
                        .IsRequired();

                    b.Navigation("Reservation");
                });

            modelBuilder.Entity("TravelAgencyApp.Models.Reservation", b =>
                {
                    b.HasOne("TravelAgencyApp.Models.TouristOffer", "TouristOffer")
                        .WithMany("Reservations")
                        .HasForeignKey("TouristOfferId")
                        .IsRequired();

                    b.HasOne("TravelAgencyApp.Models.User", "User")
                        .WithMany("Reservations")
                        .HasForeignKey("UserId")
                        .IsRequired();

                    b.Navigation("TouristOffer");

                    b.Navigation("User");
                });

            modelBuilder.Entity("TravelAgencyApp.Models.Reservation", b =>
                {
                    b.Navigation("Payments");
                });

            modelBuilder.Entity("TravelAgencyApp.Models.TouristOffer", b =>
                {
                    b.Navigation("Reservations");
                });

            modelBuilder.Entity("TravelAgencyApp.Models.User", b =>
                {
                    b.Navigation("Reservations");
                });
#pragma warning restore 612, 618
        }
    }
}
