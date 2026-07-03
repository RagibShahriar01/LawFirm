using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BLL.Services
{
    public class AdminService
    {
        AdminRepo repo;

        public AdminService(AdminRepo repo)
        {
            this.repo = repo;
        }

        public bool Login(string username, string password)
        {
            var admin = repo.GetByCredentials(username, GetMd5(password));
            return admin != null;
        }

        public static string GetMd5(string input)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                byte[] hashBytes = md5.ComputeHash(inputBytes);
                var sb = new StringBuilder();
                foreach (byte b in hashBytes)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }
    }
}
