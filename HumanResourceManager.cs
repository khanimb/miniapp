using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace miniapp
{
    public class HumanResourceManager
    {
        public List<Department> Departments { get; set; }
        public HumanResourceManager()
        {
            Departments = new List<Department>();
        }
        public void AddDepartment(string name, int workerLimit, decimal salaryLimit)
        {
            Department department = new Department(name, workerLimit, salaryLimit);
            Departments.Add(department);
        }
        public List<Department> GetDepartments()
        {
            return Departments;
        }
        public void EditDepartments(string oldName, string newName)
        {
            Department department = null;

            foreach (var d in Departments)
            {
                if (d.Name.ToLower() == oldName.ToLower())
                {
                    department = d;
                    break;
                }
            }

            if (department == null)
                throw new Exception("Bele bir department tapilmadi");

            department.Name = newName;
        }

        public void AddEmployee(string fullname, string position, decimal salary, string departmentName)
        {
            Department department = null;

            foreach (var d in Departments)
            {
                if (d.Name.ToLower() == departmentName.ToLower())
                {
                    department = d;
                    break;
                }
            }

            if (department == null)
                throw new Exception("Bele bir department tapilmadi");

            if (department.Employees.Count >= department.WorkerLimit)
                throw new Exception("Isci limiti kecdiniz");

            decimal totalSalary = 0;
            foreach (var e in department.Employees)
            {
                totalSalary += e.Salary;
            }

            if (totalSalary + salary > department.SalaryLimit)
                throw new Exception("Maas limiti kecdiniz");

            Employee employee = new Employee(fullname, position, salary, departmentName);
            department.Employees.Add(employee);
        }

        public void RemoveEmployee(string no, string departmentName)
        {
            Department department = null;

            foreach (var d in Departments)
            {
                if (d.Name.ToLower() == departmentName.ToLower())
                {
                    department = d;
                    break;
                }
            }

            if (department == null)
                throw new Exception("Bele bir department tapilmadi");

            Employee employee = null;

            foreach (var e in department.Employees)
            {
                if (e.No == no)
                {
                    employee = e;
                    break;
                }
            }

            if (employee == null)
                throw new Exception("Bele bir isci tapilmadi");

            department.Employees.Remove(employee);
        }

        public void EditEmployee(string no, string newPosition, decimal newSalary)
        {
            foreach (var department in Departments)
            {
                Employee employee = null;

                foreach (var e in department.Employees)
                {
                    if (e.No == no)
                    {
                        employee = e;
                        break;
                    }
                }

                if (employee == null)
                    continue;

                decimal totalSalary = 0;
                foreach (var emp in department.Employees)
                {
                    totalSalary += emp.Salary;
                }

                totalSalary = totalSalary - employee.Salary + newSalary;

                if (totalSalary > department.SalaryLimit)
                    throw new Exception("Maas limiti kecdiniz");

                employee.Position = newPosition;
                employee.Salary = newSalary;

                return;
            }

            throw new Exception("Bele bir isci tapilmadi");
        }

        public List<Employee> Search(string searchStr)
        {
            List<Employee> foundEmployees = new List<Employee>();
            string search = searchStr.ToLower();

            foreach (var department in Departments)
            {
                foreach (var e in department.Employees)
                {
                    string fullname = e.Fullname.ToLower();
                    string position = e.Position.ToLower();
                    string no = e.No.ToLower();

                    if (fullname.Contains(search) ||
                        position.Contains(search) ||
                        no.Contains(search))
                    {
                        foundEmployees.Add(e);
                    }
                }
            }

            return foundEmployees;
        }
    }
}
