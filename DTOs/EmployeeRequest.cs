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
        public string UserName { get; set; }
        [Required]
        public ReqType EmpReq { get; set; }
        //[JsonIgnore] better used when a third-party API is used



    }




}