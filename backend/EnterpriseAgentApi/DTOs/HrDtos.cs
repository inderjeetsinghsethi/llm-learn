using System.Collections.Generic;

namespace EnterpriseAgentApi.DTOs
{
    public class EmployeeDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public int ManagerId { get; set; }
        public string ManagerName { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public string JoiningDate { get; set; } = string.Empty;
    }

    public class DepartmentSalaryExpenseDto
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
        public decimal TotalSalaryExpense { get; set; }
        public int EmployeeCount { get; set; }
    }

    public class ProjectTimesheetDto
    {
        public int ProjectId { get; set; }
        public string ProjectName { get; set; } = string.Empty;
        public int TotalHoursLogged { get; set; }
        public int WorkerCount { get; set; }
    }

    public class LeaveTakerDto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public int TotalLeaveDays { get; set; }
        public int LeaveCount { get; set; }
    }

    public class Employee360Dto
    {
        public int EmployeeId { get; set; }
        public string EmployeeName { get; set; } = string.Empty;
        public string DepartmentName { get; set; } = string.Empty;
        public string ManagerName { get; set; } = string.Empty;
        public decimal Salary { get; set; }
        public string JoiningDate { get; set; } = string.Empty;
        public int TotalLeavesTaken { get; set; }
        public decimal TotalEarnings { get; set; } // Base + Bonus - Deductions
        public int TotalHoursLogged { get; set; }
        public List<string> LeaveTypes { get; set; } = new();
        public List<string> ProjectNames { get; set; } = new();
    }
}
