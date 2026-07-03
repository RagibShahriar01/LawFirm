using DAL.EF.Tables;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.EF
{
    public class LawFirmContext : DbContext
    {
        public LawFirmContext() 
        { 
        
        }

        public LawFirmContext(DbContextOptions<LawFirmContext> options): base(options) 
        { 
        
        }

        public virtual DbSet<Admin> Admins { get; set; }
        public virtual DbSet<Lawyer> Lawyers { get; set; }
        public virtual DbSet<Customer> Customers { get; set; }
        public virtual DbSet<Booking> Bookings { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
                optionsBuilder.UseSqlServer("Name=DbConn");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // decimal truncation
            modelBuilder.Entity<Lawyer>()
                .Property(l => l.ChargePerHour)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Admin>().HasData(new Admin
            {
                Id = 1,
                Username = "admin",
                Password = "21232f297a57a5a743894a0e4a801fc3"
            });

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Customer)
                .WithMany(c => c.Bookings)
                .HasForeignKey(b => b.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Booking>()
                .HasOne(b => b.Lawyer)
                .WithMany(l => l.Bookings)
                .HasForeignKey(b => b.LawyerId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
