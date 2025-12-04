using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace miniapp
{
    public interface IHumanResourceManager
    {
        List<Department> Departments { get; set; }
        void AddDepartment(string name, int workerLimit, decimal salaryLimit);
        List<Department> GetDepartments();
        void EditDepartments(string oldName, string newName);
        void AddEmployee(string fullname, string position, decimal salary, string departmentName);
        void RemoveEmployee(string no, string departmentName);
        void EditEmployee(string no, string newPosition, decimal newSalary);
        List<Employee> Search(string searchStr);
    }
}
