import random
from datetime import datetime, timedelta

# -----------------------------
# Config
# -----------------------------
NUM_DEPARTMENTS = 50
NUM_MANAGERS = 100
NUM_EMPLOYEES = 5000
NUM_PROJECTS = 150
NUM_LEAVES = 30000
NUM_PAYROLL = 50000
NUM_TIMESHEETS = 100000

# -----------------------------
# Seed
# -----------------------------
random.seed(42)

# -----------------------------
# Departments
# -----------------------------
departments = []

for i in range(1, NUM_DEPARTMENTS + 1):
    departments.append({
        "department_id": i,
        "department_name": f"Department_{i}"
    })

# -----------------------------
# Managers
# -----------------------------
managers = []

for i in range(1, NUM_MANAGERS + 1):
    managers.append({
        "manager_id": i,
        "manager_name": f"Manager_{i}"
    })

# -----------------------------
# Employees
# -----------------------------
employees = []

for i in range(1, NUM_EMPLOYEES + 1):
    employees.append({
        "employee_id": i,
        "employee_name": f"Employee_{i}",
        "department_id": random.randint(1, NUM_DEPARTMENTS),
        "manager_id": random.randint(1, NUM_MANAGERS),
        "salary": random.randint(30000, 150000),
        "joining_date": (
            datetime.now() - timedelta(days=random.randint(30, 2000))
        ).strftime("%Y-%m-%d")
    })

# -----------------------------
# Projects
# -----------------------------
projects = []

for i in range(1, NUM_PROJECTS + 1):
    projects.append({
        "project_id": i,
        "project_name": f"Project_{i}",
        "department_id": random.randint(1, NUM_DEPARTMENTS),
        "budget": random.randint(100000, 2000000)
    })

# -----------------------------
# Leave Records
# -----------------------------
leave_types = ["Sick", "Casual", "Earned", "Maternity", "Paternity"]

leaves = []

for i in range(1, NUM_LEAVES + 1):
    leaves.append({
        "leave_id": i,
        "employee_id": random.randint(1, NUM_EMPLOYEES),
        "leave_type": random.choice(leave_types),
        "days": random.randint(1, 15),
        "leave_date": (
            datetime.now() - timedelta(days=random.randint(1, 365))
        ).strftime("%Y-%m-%d")
    })

# -----------------------------
# Payroll
# -----------------------------
payroll = []

for i in range(1, NUM_PAYROLL + 1):
    payroll.append({
        "payroll_id": i,
        "employee_id": random.randint(1, NUM_EMPLOYEES),
        "month": f"2026-{random.randint(1,12):02}",
        "base_salary": random.randint(30000, 150000),
        "bonus": random.randint(1000, 20000),
        "deductions": random.randint(500, 5000)
    })

# -----------------------------
# Timesheets
# -----------------------------
timesheets = []

for i in range(1, NUM_TIMESHEETS + 1):
    timesheets.append({
        "timesheet_id": i,
        "employee_id": random.randint(1, NUM_EMPLOYEES),
        "project_id": random.randint(1, NUM_PROJECTS),
        "hours_logged": random.randint(1, 12),
        "work_date": (
            datetime.now() - timedelta(days=random.randint(1, 180))
        ).strftime("%Y-%m-%d")
    })

# -----------------------------
# Quick check
# -----------------------------
if __name__ == "__main__":
    import json
    import os

    print("Employees:", len(employees))
    print("Departments:", len(departments))
    print("Managers:", len(managers))
    print("Projects:", len(projects))
    print("Leaves:", len(leaves))
    print("Payroll:", len(payroll))
    print("Timesheets:", len(timesheets))

    # Save to JSON
    current_dir = os.path.dirname(os.path.abspath(__file__))
    output_path = os.path.join(current_dir, "enterprise_data.json")

    data = {
        "employees": employees,
        "departments": departments,
        "managers": managers,
        "projects": projects,
        "leaves": leaves,
        "payroll": payroll,
        "timesheets": timesheets
    }

    print(f"Saving data to {output_path}...")
    with open(output_path, "w") as f:
        json.dump(data, f, indent=2)
    print("Data saved successfully!")