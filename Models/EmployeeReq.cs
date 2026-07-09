using System;
namespace EmployeeSystem.Models
{


    public class EmployeeReq {

        public int Id { get; set; }

        public string Status { get; set; } = "Pending";
        public string DateOfReq { get; set; } = DateTime.Now.ToString("yyyy-mm-dd");
        public ReqType EmpReq { get; set; }







    }




}