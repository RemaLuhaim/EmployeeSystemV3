using System;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using EmployeeSystem.Models;


namespace EmployeeSystem.DTOs
{


    public class EmployeeRespons
    {

        [JsonIgnore]
        public string ENum { get; set; }
        
        public EmployeeDep EmpDep { get; set; }
        public string FullName { get; set; }
        public string DateOfBirth { get; set; }
        public ReqType EmpReq { get; set; }
        public string DateOfReq { get; set; } = DateTime.Now.ToString("yyyy-mm-dd");
        public string Status { get; set; } = "Pending";




    }




}