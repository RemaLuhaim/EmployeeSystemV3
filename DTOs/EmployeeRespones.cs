using System;
using EmployeeSystem.Models;
using System.ComponentModel.DataAnnotations;


namespace EmployeeSystem.DTOs
{


    public class EmployeeRespones
    {

    
        public string ENum { get; set; }
        public EmployeeDep EmpDep { get; set; }
        public string FullName { get; set; }
        public string DateOfBirth { get; set; }
        public ReqType EmpReq { get; set; }
        public string TimeOfReq { get; set; } = DateTime.Now.ToString("yyyy-mm-dd");
        public string Status { get; set; } = "Pending";




    }




}