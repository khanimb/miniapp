using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace miniapp
{
    public class Employee
    {
        private static int _employeeCounter = 1000;
        public string No { get; private set; }
        public string Fullname { get; private set; }
        private string _position;
        public string Position
        {
            get => _position;
            set
            {
                if (string.IsNullOrWhiteSpace(value) || value.Length < 2)
                    throw new Exception("Position minimum 2 hərfdən ibarət olmalıdır.");
                _position = value;
            }
        }
        private decimal _salary;
        public decimal Salary
        {
            get => _salary;
            set
            {
                if (value < 250)
                    throw new Exception("Salary 250-dən az ola bilməz.");
                _salary = value;
            }
        }
        public string DepartmentName { get; private set; }

        public Employee(string fullname, string position, decimal salary, string departmentName)
        {
            Fullname = fullname;
            Position = position;
            Salary = salary;
            DepartmentName = departmentName;

            No = departmentName.Substring(0, 2).ToUpper() + _employeeCounter;
            _employeeCounter++;
        }
    }
}
