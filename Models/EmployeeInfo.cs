using System;

namespace EmployeeSystem.Models 
{

    public class EmployeeInfo
    {
        public int Id { get; set; }

        public string UseerName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Nid { get; set; }//id
        public string ENum { get; set; }//id
        public string Gender { get; set; }
        public string DateOfBirth { get; set; }
        public EmployeeDep EmpDep { get; set; }

        public List<EmployeeReq> EmployeeRequest { get; set; } = new List<EmployeeReq>();//Many





    }



}