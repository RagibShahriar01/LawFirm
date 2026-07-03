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
    public class LawyerService
    {
        LawyerRepo repo;
        Mapper mapper;

        public LawyerService(LawyerRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public List<LawyerDTO> Get() => mapper.Map<List<LawyerDTO>>(repo.Get());
        public LawyerDTO Get(int id) => mapper.Map<LawyerDTO>(repo.Get(id));
        public List<LawyerDTO> GetPending() => mapper.Map<List<LawyerDTO>>(repo.GetPending());
        public List<LawyerDTO> GetApproved() => mapper.Map<List<LawyerDTO>>(repo.GetApproved());

        public bool Register(LawyerDTO dto)
        {
            var lawyer = mapper.Map<Lawyer>(dto);
            lawyer.Password = GetMd5(dto.Password!);
            lawyer.Status = 0;
            return repo.Create(lawyer);
        }

        public bool Update(LawyerDTO dto)
        {
            var exobj = repo.Get(dto.Id);
            exobj.Name = dto.Name;
            exobj.Age = dto.Age ??0;
            exobj.Phone = dto.Phone;
            exobj.LawPassedFrom = dto.LawPassedFrom;
            exobj.CaseWon = dto.CaseWon ??0;
            exobj.CaseLost = dto.CaseLost??0;
            exobj.Experience = dto.Experience ?? 0;
            exobj.Speciality = dto.Speciality;
            exobj.ChargePerHour = dto.ChargePerHour ?? 0;
            return repo.Update(exobj);
        }

        public bool Delete(int id) => repo.Delete(id);
        public bool Approve(int id) => repo.Approve(id);
        public bool Reject(int id) => repo.Reject(id);

        public LawyerDTO Login(string username, string password)
        {
            var l = repo.GetByCredentials(username, GetMd5(password));
            return mapper.Map<LawyerDTO>(l);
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


        public LawyerDTO GetByPhone(string phone)
        {
            var l = repo.GetByPhone(phone);
            return mapper.Map<LawyerDTO>(l);
        }

        public bool UpdatePassword(int id, string newPassword)
        {
            return repo.UpdatePassword(id, GetMd5(newPassword));
        }

    }
}
