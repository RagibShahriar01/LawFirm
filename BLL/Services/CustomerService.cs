using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace BLL.Services
{
    public class CustomerService
    {
        CustomerRepo repo;
        Mapper mapper;

        public CustomerService(CustomerRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<CustomerDTO> Get() => mapper.Map<List<CustomerDTO>>(repo.Get());
        public CustomerDTO Get(int id) => mapper.Map<CustomerDTO>(repo.Get(id));

        public bool Register(CustomerDTO dto)
        {
            var customer = mapper.Map<Customer>(dto);
            customer.Password = GetMd5(dto.Password!);
            return repo.Create(customer);
        }

        public bool Update(CustomerDTO dto)
        {
            var exobj = repo.Get(dto.Id);
            exobj.Name = dto.Name;
            exobj.Age = dto.Age ?? 0;
            exobj.Phone = dto.Phone;
            exobj.Address = dto.Address;
            return repo.Update(exobj);
        }

        public bool Delete(int id) => repo.Delete(id);

        public CustomerDTO Login(string username, string password)
        {
            var c = repo.GetByCredentials(username, GetMd5(password));
            return mapper.Map<CustomerDTO>(c);
        }

        public bool UsernameExists(string username)
        {
            return repo.UsernameExists(username);
        }

        public bool PhoneExists(string phone)
        {
            return repo.PhoneExists(phone);
        }

        static string GetMd5(string input)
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



        public CustomerDTO GetByPhone(string phone)
        {
            var c = repo.GetByPhone(phone);
            return mapper.Map<CustomerDTO>(c);
        }

        public bool UpdatePassword(int id, string newPassword)
        {
            return repo.UpdatePassword(id, GetMd5(newPassword));
        }
    }
}
