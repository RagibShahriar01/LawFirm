using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class CustomerRepo
    {
        LawFirmContext db;

        public CustomerRepo(LawFirmContext db)
        {
            this.db = db;
        }

        public bool Create(Customer c)
        {
            db.Customers.Add(c);
            return db.SaveChanges() > 0;
        }

        public Customer Get(int id)
        {
            return db.Customers.Find(id)!;
        }

        public List<Customer> Get()
        {
            return db.Customers.ToList();
        }

        public bool Update(Customer c)
        {
            var exobj = Get(c.Id);
            db.Entry(exobj).CurrentValues.SetValues(c);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            var bookings = db.Bookings.Where(b => b.CustomerId == id).ToList();
            db.Bookings.RemoveRange(bookings);
            var exobj = Get(id);
            db.Customers.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public Customer GetByCredentials(string username, string password)
        {
            return db.Customers.FirstOrDefault(c => c.Username == username && c.Password == password)!;
        }

        public bool UsernameExists(string username)
        {
            return db.Customers.Any(c => c.Username == username);
        }

        public bool PhoneExists(string phone)
        {
            return db.Customers.Any(c => c.Phone == phone);
        }

        public Customer GetByPhone(string phone)
        {
            return db.Customers.FirstOrDefault(c => c.Phone == phone)!;
        }

        public bool UpdatePassword(int id, string newPassword)
        {
            var exobj = Get(id);
            exobj.Password = newPassword;
            return db.SaveChanges() > 0;
        }

    }
}
