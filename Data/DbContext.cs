using System.Numerics;
using EmployeeSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeSystem.Data
{

    public class ClinicDbContext : DbContext 
    {
        public ClinicDbContext(DbContextOptions<ClinicDbContext> options)
            : base(options)
        {
        }

        public DbSet<EmployeeDep> EmployeeDepartment { get; set; } //Tables
        public DbSet<EmployeeInfo> EmployeeInformations { get; set; }
        public DbSet<EmployeeReq> EmployeeRequest { get; set; }
    }




}