namespace miniapp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            HumanResourceManager hr = new HumanResourceManager();

            while (true)
            {
                Console.WriteLine("\n--- HR MANAGEMENT SYSTEM ---");
                Console.WriteLine("1. Department elave et");
                Console.WriteLine("2. Butun departmentleri goster");
                Console.WriteLine("3. Department adini deyis");
                Console.WriteLine("4. Employee elave et");
                Console.WriteLine("5. Employee sil");
                Console.WriteLine("6. Employee deyisdir");
                Console.WriteLine("7. Employee axtar");
                Console.WriteLine("0. Cix");
                Console.Write("Seciminizi daxil edin: ");

                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            Console.Write("Department adi: ");
                            string dName = Console.ReadLine();
                            Console.Write("Worker limit: ");
                            int wLimit = int.Parse(Console.ReadLine());
                            Console.Write("Salary limit: ");
                            decimal sLimit = decimal.Parse(Console.ReadLine());
                            hr.AddDepartment(dName, wLimit, sLimit);
                            Console.WriteLine("Department elave olundu!");
                            break;

                        case "2":
                            var depts = hr.GetDepartments();
                            Console.WriteLine("\n--- Butun Departmentler ---");
                            foreach (var d in depts)
                            {
                                Console.WriteLine($"Ad: {d.Name}, Limit: {d.WorkerLimit}, Maas limiti: {d.SalaryLimit}");
                                Console.WriteLine("Isciler:");
                                foreach (var e in d.Employees)
                                    Console.WriteLine($"   {e.No} - {e.Fullname} - {e.Position} - {e.Salary}");
                            }
                            break;

                        case "3":
                            Console.Write("Kohne department adi: ");
                            string oldName = Console.ReadLine();
                            Console.Write("Yeni department adi: ");
                            string newName = Console.ReadLine();
                            hr.EditDepartments(oldName, newName);
                            Console.WriteLine("Department adi deyisdirildi!");
                            break;

                        case "4":
                            Console.Write("Employee adi: ");
                            string eName = Console.ReadLine();
                            Console.Write("Vezife: ");
                            string ePos = Console.ReadLine();
                            Console.Write("Maas: ");
                            decimal eSalary = decimal.Parse(Console.ReadLine());
                            Console.Write("Department adi: ");
                            string depName = Console.ReadLine();
                            hr.AddEmployee(eName, ePos, eSalary, depName);
                            Console.WriteLine("Employee elave olundu!");
                            break;

                        case "5":
                            Console.Write("Employee No: ");
                            string no = Console.ReadLine();
                            Console.Write("Department adi: ");
                            string depForRemove = Console.ReadLine();
                            hr.RemoveEmployee(no, depForRemove);
                            Console.WriteLine("Employee silindi!");
                            break;

                        case "6":
                            Console.Write("Employee No: ");
                            string noEdit = Console.ReadLine();
                            Console.Write("Yeni vezife: ");
                            string newPos = Console.ReadLine();
                            Console.Write("Yeni maas: ");
                            decimal newSalary = decimal.Parse(Console.ReadLine());
                            hr.EditEmployee(noEdit, newPos, newSalary);
                            Console.WriteLine("Employee deyisdirildi!");
                            break;

                        case "7":
                            Console.Write("Axtarilacaq soz: ");
                            string search = Console.ReadLine();
                            var res = hr.Search(search);
                            Console.WriteLine("\n--- Axtaris Neticesi ---");
                            foreach (var e in res)
                                Console.WriteLine($"{e.No} - {e.Fullname} - {e.Position} - {e.Salary} - {e.DepartmentName}");
                            break;

                        case "0":
                            return;

                        default:
                            Console.WriteLine("Duzgun secim daxil edin!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Xeta: " + ex.Message);
                }
            }
        }
    }
}
