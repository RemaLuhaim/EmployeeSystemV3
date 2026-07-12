using EmployeeSystem.DTOs;
using EmployeeSystem.Data;
using EmployeeSystem.Interface;
using Microsoft.EntityFrameworkCore;


namespace EmployeeSystem.CQRS {



public class EmpRequest : IEmpRequest {

 private readonly EmployeeSystemDbContext _context;

        public EmpRequest(EmployeeSystemDbContext context) {

            _context = context;

        }

        public async Task <EmployeeRespons> EmpReq (EmployeeRequest dto) { 
        
        
        
        }



    }




} 