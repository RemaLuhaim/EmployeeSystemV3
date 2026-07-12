using AutoMapper;
using EmployeeSystem.DTOs;
using EmployeeSystem.Models;

namespace EmployeeSystem.Mappings
{
    public class EmpRequestMapper : Profile
    {
        public EmpRequestMapperProfile()
        {
            CreateMap<EmployeeRequest, EmployeeReq>();
            CreateMap<EmployeeReq, EmployeeRespons>();
        }
    }
}