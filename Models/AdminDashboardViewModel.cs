using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TravelAgencyApp.Models
{
    public class AdminDashboardViewModel
    {
        public List<RecentReservation> RecentReservations { get; set; }
        public List<RecentActivity> RecentActivities { get; set; }
        public List<User> Users { get; set; }
        public int TotalUsers { get; set; }
        public int TotalOffers { get; set; }
        public int TotalReservations { get; set; }
        public int PendingReservations { get; set; }
        
        public double UsersGrowthPercentage { get; set; }
        public double OffersGrowthPercentage { get; set; }
        public double ReservationsGrowthPercentage { get; set; }
        public double PendingReservationsGrowthPercentage { get; set; }
        
        public List<RevenueDataPoint> RevenueData { get; set; }
        public decimal MaxRevenue { get; set; }
    }

    public class RecentActivity
    {
        public string Type { get; set; } 
        public string Title { get; set; }
        public string Description { get; set; }
        public DateTime Date { get; set; }
        public string IconClass { get; set; }
        public string ColorClass { get; set; }
        
        public string TimeAgo
        {
            get
            {
                var timeSpan = DateTime.Now - Date;
                
                if (timeSpan.TotalMinutes < 1)
                    return "À l'instant";
                if (timeSpan.TotalMinutes < 60)
                    return $"Il y a {timeSpan.Minutes} minute{(timeSpan.Minutes > 1 ? "s" : "")}";
                if (timeSpan.TotalHours < 24)
                    return $"Il y a {timeSpan.Hours} heure{(timeSpan.Hours > 1 ? "s" : "")}";
                if (timeSpan.TotalDays < 30)
                    return $"Il y a {timeSpan.Days} jour{(timeSpan.Days > 1 ? "s" : "")}";
                if (timeSpan.TotalDays < 365)
                    return $"Il y a {timeSpan.Days / 30} mois";
                
                return $"Il y a {timeSpan.Days / 365} an{(timeSpan.Days / 365 > 1 ? "s" : "")}";
            }
        }
    }

    public class RecentReservation
    {
        public string ClientName { get; set; }
        public string ClientPhoto { get; set; }
        public string OfferTitle { get; set; }
        public int NumberOfPeople { get; set; }
        public DateTime ReservationDate { get; set; }
        public string Status { get; set; }
    }
    
    public class RevenueDataPoint
    {
        public string Period { get; set; }
        public decimal Revenue { get; set; }
    }
}