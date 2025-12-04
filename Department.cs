using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace miniapp
{
    public class Department
    {
        private string _name;
        public string Name
        {
            get => _name;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 2)
                    throw new Exception("Department adı minimum 2 hərf olmalıdır.");
                _name = value;
            }
        }
        private int _workerLimit;
        public int WorkerLimit
        {
            get => _workerLimit;
            private set
            {
                if (value < 1)
                    throw new Exception("WorkerLimit minimum 1 olmalıdır.");

                _workerLimit = value;
            }
        }
        private decimal _salaryLimit;
        public decimal SalaryLimit
        {
            get => _salaryLimit;
            private set
            {
                if (value < 250)
                    throw new Exception("SalaryLimit minimum 250 olmalıdır.");

                _salaryLimit = value;
            }
        }
        public List<Employee> Employees { get; set; }
        public Department(string name, int workerlimit, decimal salarylimit)
        {
            Name = name;
            WorkerLimit = workerlimit;
            SalaryLimit = salarylimit;
            Employees = new List<Employee>();
        }

        public decimal CalcSalaryAverage()
        {
            decimal salaryAverage = 0;
            foreach (var employee in Employees)
            {
                salaryAverage += employee.Salary;
            }
            return salaryAverage / Employees.Count;
        }
    }
}
