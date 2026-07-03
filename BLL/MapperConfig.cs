using AutoMapper;
using System;
using System.Collections.Generic;
using System.Text;
using BLL.DTOs;
using DAL.EF.Tables;

namespace BLL
{
    public class MapperConfig
    {
        static MapperConfiguration config = new MapperConfiguration(cfg =>
        {
            cfg.CreateMap<Lawyer, LawyerDTO>().ReverseMap();
            cfg.CreateMap<Customer, CustomerDTO>().ReverseMap();

            cfg.CreateMap<Booking, BookingDTO>()
                .ForMember(d => d.CustomerName, opt => opt.MapFrom(s => s.Customer != null ? s.Customer.Name : ""))
                .ForMember(d => d.CustomerPhone, opt => opt.MapFrom(s => s.Customer != null ? s.Customer.Phone : ""))
                .ForMember(d => d.CustomerAddress, opt => opt.MapFrom(s => s.Customer != null ? s.Customer.Address : ""))
                .ForMember(d => d.LawyerName, opt => opt.MapFrom(s => s.Lawyer != null ? s.Lawyer.Name : ""))
                .ForMember(d => d.LawyerPhone, opt => opt.MapFrom(s => s.Lawyer != null ? s.Lawyer.Phone : ""))
                .ForMember(d => d.LawyerSpeciality, opt => opt.MapFrom(s => s.Lawyer != null ? s.Lawyer.Speciality : ""))
                .ForMember(d => d.LawyerChargePerHour, opt => opt.MapFrom(s => s.Lawyer != null ? s.Lawyer.ChargePerHour : 0))
                .ReverseMap();
        });

        public static Mapper GetMapper() => new Mapper(config);

    }
}
