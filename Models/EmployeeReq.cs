using System;
namespace EmployeeSystem.Models
{


    public class EmployeeReq {


        public string Status { get; set; } = "Pending";
        public string TimeOfReq { get; set; } = DateTime.Now.ToString("yyyy-mm-dd");
        public ReqType EmpReq { get; set; }







    }




}