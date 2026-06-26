using System;

namespace EnterpriseAgentApi.Models
{
    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }

    public class Manager
    {
        public int ManagerId { get; set; }
        public string ManagerName { get; set; } = string.Empty;
    }

    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public int ManagerId { get; set; }
        public decimal Salary { get; set; }
        public string JoiningDate { get; set; } = string.Empty; // Format: YYYY-MM-DD
    }

    public class Project
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public decimal Budget { get; set; }
    }

    public class Leave
    {
        public int LeaveId { get; set; }
        public int EmployeeId { get; set; }
        public string LeaveType { get; set; } = string.Empty;
        public int Days { get; set; }
        public string LeaveDate { get; set; } = string.Empty; // Format: YYYY-MM-DD
    }

    public class Payroll
    {
        public int PayrollId { get; set; }
        public int EmployeeId { get; set; }
        public string Month { get; set; } = string.Empty; // Format: YYYY-MM
        public decimal BaseSalary { get; set; }
        public decimal Bonus { get; set; }
        public decimal Deductions { get; set; }
    }

    public class Timesheet
    {
        public int TimesheetId { get; set; }
        public int EmployeeId { get; set; }
        public int ProjectId { get; set; }
        public int HoursLogged { get; set; }
        public string WorkDate { get; set; } = string.Empty; // Format: YYYY-MM-DD
    }
}
