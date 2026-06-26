using System;
using System.Collections.Generic;
using EnterpriseAgentApi.Models;

namespace EnterpriseAgentApi.Data
{
    public static class HrData
    {
        public static List<Department> Departments { get; } = new();
        public static List<Manager> Managers { get; } = new();
        public static List<Employee> Employees { get; } = new();
        public static List<Project> Projects { get; } = new();
        public static List<Leave> Leaves { get; } = new();
        public static List<Payroll> Payrolls { get; } = new();
        public static List<Timesheet> Timesheets { get; } = new();

        static HrData()
        {
            var random = new Random(42);
            var refDate = new DateTime(2026, 6, 26);

            // Departments
            for (int i = 1; i <= 50; i++)
            {
                Departments.Add(new Department { DepartmentId = i, DepartmentName = $"Department_{i}" });
            }

            // Managers
            for (int i = 1; i <= 100; i++)
            {
                Managers.Add(new Manager { ManagerId = i, ManagerName = $"Manager_{i}" });
            }

            // Employees
            for (int i = 1; i <= 5000; i++)
            {
                Employees.Add(new Employee
                {
                    EmployeeId = i,
                    EmployeeName = $"Employee_{i}",
                    DepartmentId = random.Next(1, 51),
                    ManagerId = random.Next(1, 101),
                    Salary = random.Next(30000, 150001),
                    JoiningDate = refDate.AddDays(-random.Next(30, 2000)).ToString("yyyy-MM-dd")
                });
            }

            // Projects
            for (int i = 1; i <= 150; i++)
            {
                Projects.Add(new Project
                {
                    ProjectId = i,
                    ProjectName = $"Project_{i}",
                    DepartmentId = random.Next(1, 51),
                    Budget = random.Next(100000, 2000001)
                });
            }

            // Leaves
            string[] leaveTypes = { "Sick", "Casual", "Earned", "Maternity", "Paternity" };
            for (int i = 1; i <= 30000; i++)
            {
                Leaves.Add(new Leave
                {
                    LeaveId = i,
                    EmployeeId = random.Next(1, 5001),
                    LeaveType = leaveTypes[random.Next(leaveTypes.Length)],
                    Days = random.Next(1, 16),
                    LeaveDate = refDate.AddDays(-random.Next(1, 366)).ToString("yyyy-MM-dd")
                });
            }

            // Payroll
            for (int i = 1; i <= 50000; i++)
            {
                Payrolls.Add(new Payroll
                {
                    PayrollId = i,
                    EmployeeId = random.Next(1, 5001),
                    Month = $"2026-{random.Next(1, 13):D2}",
                    BaseSalary = random.Next(30000, 150001),
                    Bonus = random.Next(1000, 20001),
                    Deductions = random.Next(500, 5001)
                });
            }

            // Timesheets
            for (int i = 1; i <= 100000; i++)
            {
                Timesheets.Add(new Timesheet
                {
                    TimesheetId = i,
                    EmployeeId = random.Next(1, 5001),
                    ProjectId = random.Next(1, 151),
                    HoursLogged = random.Next(1, 13),
                    WorkDate = refDate.AddDays(-random.Next(1, 181)).ToString("yyyy-MM-dd")
                });
            }
        }
    }
}
