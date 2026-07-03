using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repos
{
    public class BookingRepo
    {
        LawFirmContext db;

        public BookingRepo(LawFirmContext db)
        {
            this.db = db;
        }

        public bool Create(Booking b)
        {
            db.Bookings.Add(b);
            return db.SaveChanges() > 0;
        }

        public List<Booking> Get()
        {
            return db.Bookings.Include(b => b.Customer).Include(b => b.Lawyer).ToList();
        }

        public List<Booking> GetPending()
        {
            return db.Bookings
                .Include(b => b.Customer)
                .Include(b => b.Lawyer)
                .Where(b => b.PaymentStatus == 0).ToList();
        }

        public List<Booking> GetByCustomer(int customerId)
        {
            return db.Bookings
                .Include(b => b.Lawyer)
                .Where(b => b.CustomerId == customerId).ToList();
        }

        public List<Booking> GetByLawyer(int lawyerId)
        {
            return db.Bookings
                .Include(b => b.Customer)
                .Where(b => b.LawyerId == lawyerId && b.PaymentStatus == 1).ToList();
        }

        public bool Approve(int id)
        {
            var exobj = db.Bookings.Find(id)!;
            exobj.PaymentStatus = 1;
            return db.SaveChanges() > 0;
        }

        public bool Reject(int id)
        {
            var exobj = db.Bookings.Find(id)!;
            exobj.PaymentStatus = 2;
            return db.SaveChanges() > 0;
        }

        public bool AlreadyBooked(int customerId, int lawyerId)
        {
            return db.Bookings.Any(b =>
                b.CustomerId == customerId &&
                b.LawyerId == lawyerId &&
                (b.PaymentStatus == 0 || b.PaymentStatus == 1));
        }
    }
}
