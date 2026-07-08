using System.Numerics;
using EmployeeSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeSystem.Data
{

    public class EmployeeSystemDbContext : DbContext 
    {
        public EmployeeSystemDbContext(DbContextOptions<EmployeeSystemDbContext> options)
            : base(options)
        {
        }

        public DbSet<EmployeeDep> EmployeeDepartment { get; set; } //Tables
        public DbSet<EmployeeInfo> EmployeeInformations { get; set; }
        public DbSet<EmployeeReq> EmployeeRequest { get; set; }
    }




}