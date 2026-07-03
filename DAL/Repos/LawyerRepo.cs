using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class LawyerRepo
    {
        LawFirmContext db;

        public LawyerRepo(LawFirmContext db)
        {
            this.db = db;
        }

        public bool Create(Lawyer l)
        {
            db.Lawyers.Add(l);
            return db.SaveChanges() > 0;
        }

        public Lawyer Get(int id)
        {
            return db.Lawyers.Find(id)!;
        }

        public List<Lawyer> Get()
        {
            return db.Lawyers.ToList();
        }

        public List<Lawyer> GetPending()
        {
            return db.Lawyers.Where(l => l.Status == 0).ToList();
        }

        public List<Lawyer> GetApproved()
        {
            return db.Lawyers.Where(l => l.Status == 1).ToList();
        }

        public bool Update(Lawyer l)
        {
            var exobj = Get(l.Id);
            db.Entry(exobj).CurrentValues.SetValues(l);
            return db.SaveChanges() > 0;
        }

        public bool Delete(int id)
        {
            
            var bookings = db.Bookings.Where(b => b.LawyerId == id).ToList();
            db.Bookings.RemoveRange(bookings);
            var exobj = Get(id);
            db.Lawyers.Remove(exobj);
            return db.SaveChanges() > 0;
        }

        public bool Approve(int id)
        {
            var exobj = Get(id);
            exobj.Status = 1;
            return db.SaveChanges() > 0;
        }

        public bool Reject(int id)
        {
            var exobj = Get(id);
            exobj.Status = 2;
            return db.SaveChanges() > 0;
        }

        public Lawyer GetByCredentials(string username, string password)
        {
            return db.Lawyers.FirstOrDefault(l =>
                l.Username == username && l.Password == password && l.Status == 1)!;
        }


        public bool UsernameExists(string username)
        {
            return db.Lawyers.Any(l => l.Username == username);
        }

        public bool PhoneExists(string phone)
        {
            return db.Lawyers.Any(l => l.Phone == phone);
        }



        public Lawyer GetByPhone(string phone)
        {
            return db.Lawyers.FirstOrDefault(l => l.Phone == phone)!;
        }

        public bool UpdatePassword(int id, string newPassword)
        {
            var exobj = Get(id);
            exobj.Password = newPassword;
            return db.SaveChanges() > 0;
        }

    }
}
