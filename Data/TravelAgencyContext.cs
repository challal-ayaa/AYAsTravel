using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TravelAgencyApp.Models;

namespace TravelAgencyApp.Data
{
    public class TravelAgencyContext : IdentityDbContext<User>
    {
        public TravelAgencyContext(DbContextOptions<TravelAgencyContext> options) : base(options)
        {
        }

        public new DbSet<User> Users { get; set; }
        public DbSet<TouristOffer> TouristOffers { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
            modelBuilder.Entity<User>(entity =>
            {
                entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            
            modelBuilder.Entity<TouristOffer>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Title).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Destination).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Description).IsRequired();
                entity.Property(e => e.Image).HasMaxLength(500);
                entity.Property(e => e.Program).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
            });

            
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(20);
                entity.Property(e => e.ReservationDate).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.NumberOfPeople).IsRequired();

                
                entity.HasOne(r => r.User)
                      .WithMany(u => u.Reservations)
                      .HasForeignKey(r => r.UserId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.TouristOffer)
                      .WithMany(to => to.Reservations)
                      .HasForeignKey(r => r.TouristOfferId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(50);
                entity.Property(e => e.PaymentDate).HasDefaultValueSql("GETDATE()");
                
                
                entity.Ignore(e => e.ProofOfTransfer);

                
                entity.HasOne(p => p.Reservation)
                      .WithMany(r => r.Payments)
                      .HasForeignKey(p => p.ReservationId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            
            modelBuilder.Entity<Comment>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.AuthorName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AuthorEmail).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Content).IsRequired().HasMaxLength(500);
                entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETDATE()");
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });

            
            var fixedDate = new DateTime(2025, 1, 1);
            


            modelBuilder.Entity<TouristOffer>().HasData(
                new TouristOffer
                {
                    Id = 1,
                    Title = "Paris City Break",
                    Destination = "Paris, France",
                    Description = "Découvrez la ville de l'amour avec ses monuments emblématiques.",
                    Price = 499.99m,
                    StartDate = fixedDate.AddDays(10),
                    EndDate = fixedDate.AddDays(13),
                    Image = "/images/paris.jpg",
                    Program = "Jour 1: Arrivée à Paris\n- Check-in à l'hôtel\n- Visite de la Tour Eiffel\n\nJour 2: Exploration de Paris\n- Musée du Louvre\n- Cathédrale Notre-Dame\n- Croisière sur la Seine\n\nJour 3: Versailles\n- Château de Versailles\n- Retour à Paris\n- Dîner de clôture",
                    IsActive = true,
                    CreatedAt = fixedDate
                },
                new TouristOffer
                {
                    Id = 2,
                    Title = "Séjour à Marrakech",
                    Destination = "Marrakech, Maroc",
                    Description = "Immergez-vous dans l'atmosphère envoûtante de Marrakech.",
                    Price = 399.99m,
                    StartDate = fixedDate.AddDays(15),
                    EndDate = fixedDate.AddDays(18),
                    Image = "/images/marrakech.jpg",
                    Program = "Jour 1: Arrivée à Marrakech\n- Check-in au Riad\n- Place Jemaa el-Fnaa\n- Souks de Marrakech\n\nJour 2: Découverte de la ville\n- Musée de Marrakech\n- Bahia Palace\n- Saadian Tombs\n\nJour 3: Excursion\n- Jardin Majorelle\n- Visite d'une coopérative\n- Retour et détente",
                    IsActive = true,
                    CreatedAt = fixedDate
                },
                new TouristOffer
                {
                    Id = 3,
                    Title = "Escapade à Istanbul",
                    Destination = "Istanbul, Turquie",
                    Description = "Explorez les trésors de l'ancienne Constantinople.",
                    Price = 599.99m,
                    StartDate = fixedDate.AddDays(20),
                    EndDate = fixedDate.AddDays(23),
                    Image = "/images/istanbul.jpg",
                    Program = "Jour 1: Arrivée à Istanbul\n- Check-in à l'hôtel\n- Mosquée Bleue\n- Basilique Sainte-Sophie\n\nJour 2: Exploration historique\n- Hippodrome\n- Citerne Basilique\n- Grand Bazar\n\nJour 3: Côté asiatique\n- Tour de Galata\n- Bosphore en bateau\n- Retour",
                    IsActive = true,
                    CreatedAt = fixedDate
                }
            );

            
            // Note: Reservation seed data with UserId as string will need to be updated after user creation
            // For now, we'll skip reservation seed data that depends on specific user IDs
            // as Identity generates string IDs that are not predictable
        }
    }
}