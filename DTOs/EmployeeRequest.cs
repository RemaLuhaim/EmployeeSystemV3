using System;
using EmployeeSystem.Models;
using System.ComponentModel.DataAnnotations;


namespace EmployeeSystem.DTOs {


    public class EmployeeRequest {

        [Required]
        public string ENum { get; set; }
        public EmployeeDep EmpDep { get; set; }
        [Required]
        public string Email { get; set; }
        [Required]
        public string FullName { get; set; }
        [Required]
        public ReqType EmpReq { get; set; }



    }




}