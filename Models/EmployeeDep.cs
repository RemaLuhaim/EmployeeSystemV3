using System;
namespace EmployeeSystem.Models {


    public class  EmployeeDep
    {
        public string Department { get; set; } = "Digital Platforms";
        public string ManagerName { get; set; }

        public List<EmployeeInfo> EmployeeInformation { get; set; } = new List<EmployeeInfo>();//Many

        



    }




}