using DAL.EF;
using DAL.EF.Tables;
using System;
using System.Collections.Generic;
using System.Text;

namespace DAL.Repos
{
    public class AdminRepo
    {
        LawFirmContext db;

        public AdminRepo(LawFirmContext db)
        {
            this.db = db;
        }

        public Admin GetByCredentials(string username, string password)
        {
            return db.Admins.FirstOrDefault(a => a.Username == username && a.Password == password)!;
        }
    }
}
