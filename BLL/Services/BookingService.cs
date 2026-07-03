using AutoMapper;
using BLL.DTOs;
using DAL.EF.Tables;
using DAL.Repos;
using System;
using System.Collections.Generic;
using System.Text;

namespace BLL.Services
{
    public class BookingService
    {
        BookingRepo repo;
        Mapper mapper;

        public BookingService(BookingRepo repo)
        {
            this.repo = repo;
            mapper = MapperConfig.GetMapper();
        }

        public bool Create(BookingDTO dto)
        {
            var booking = new Booking
            {
                CustomerId = dto.CustomerId,
                LawyerId = dto.LawyerId,
                BkashPhone = dto.BkashPhone,
                TransactionNumber = dto.TransactionNumber,
                PaymentStatus = 0,
                CreatedAt = DateTime.Now
            };
            return repo.Create(booking);
        }

        public List<BookingDTO> Get() => mapper.Map<List<BookingDTO>>(repo.Get());
        public List<BookingDTO> GetPending() => mapper.Map<List<BookingDTO>>(repo.GetPending());
        public List<BookingDTO> GetByCustomer(int id) => mapper.Map<List<BookingDTO>>(repo.GetByCustomer(id));
        public List<BookingDTO> GetByLawyer(int id) => mapper.Map<List<BookingDTO>>(repo.GetByLawyer(id));

        public bool Approve(int id) => repo.Approve(id);
        public bool Reject(int id) => repo.Reject(id);
        public bool AlreadyBooked(int customerId, int lawyerId) => repo.AlreadyBooked(customerId, lawyerId);
    }
}
