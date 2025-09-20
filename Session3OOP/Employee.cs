using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Session3OOP
{
    internal class Employee : IComparable
    {


        #region Properties and Attributes

        //Prperties & Attributes
        private int id;
        private string? name;
        public SecurityLevel SecLev { get; set; }
        private double salary;
        public HiringDate Date { get; set; }
        public Gender Gender { get; set; }

        #endregion

        #region Constructor

        public Employee()
        {
            Date = new HiringDate();
        }
        #endregion

        #region Print Override

        //Print Override
        public override string ToString()
        {
            string formatSalary = String.Format("{0:C}", salary);
            return $"ID: {id}\nName: {name}\nSecurity Level: {SecLev}\nSalary: {formatSalary}\nHiring Date: {Date}\nGender:{Gender}\n";
        }

        #endregion

        #region Creating Employee

        //Creating Employee
        public static Employee[] CraeteEmployees(int s) //Need Clarification for Static
        {
            if (s > 0 && !(s < 0))
            {
                Employee[] emp = new Employee[s];
                for (int i = 0; i < s; ++i)
                {
                    emp[i] = new Employee();
                }
                return emp;
            }
            return null;
        }

        #endregion

        #region Inserting Data Method

        //Insertig Data

        public static void InsertData(Employee[] employees)
        {
            if (employees == null || employees.Length == 0)
            {
                Console.WriteLine("There is No Emplyee!!");
            }
            else
            {
                bool p = false;
                for (int i = 0; i < employees.Length; ++i)
                {
                    Console.WriteLine($"Enter Data of Emplyee{i + 1}");
                    Console.WriteLine("========================================");


                    Console.Write("Enter the ID: ");
                    p = int.TryParse(Console.ReadLine(), out employees[i].id);
                    while (!p)
                    {
                        Console.Write("Enter Valid ID again:");
                        p = int.TryParse(Console.ReadLine(), out employees[i].id);
                    }


                    Console.Write("Enter the Name: "); employees[i].name = Console.ReadLine();


                    Console.Write("Enter the Security Level [Guest, Developer, Secertary, DBA]: "); SecurityLevel sec;
                    p = Enum.TryParse(Console.ReadLine(), out sec);
                    while (!p)
                    {
                        Console.WriteLine("Enter Valid Choice!");
                        Console.Write("Enter the Security Level [Guest, Developer, Secertary, DBA]: ");
                        p = Enum.TryParse(Console.ReadLine(), out sec);
                    }
                    employees[i].SecLev = sec;


                    Console.Write("Enter the Salary: ");
                    p = double.TryParse(Console.ReadLine(), out employees[i].salary);
                    while (!p)
                    {
                        Console.Write("Enter Valid Salary again:");
                        p = double.TryParse(Console.ReadLine(), out employees[i].salary);
                    }

                    Console.Write("Enter the Gender [Male, Female]: "); Gender gen;
                    p = Enum.TryParse(Console.ReadLine(), out gen);
                    while (!p)
                    {
                        Console.WriteLine("Enter Valid Gender Choice");
                        Console.Write("Enter the Gender [Male, Female]: ");
                        p = Enum.TryParse(Console.ReadLine(), out gen);
                    }
                    employees[i].Gender = gen;

                    Console.WriteLine("Enter the Hiring Date:-"); int t;
                    do
                    {
                        Console.Write("Enter the Day: ");
                        p = int.TryParse(Console.ReadLine(), out t);
                        if (p)
                        {
                            employees[i].Date.Day = t;
                            Console.Write("Enter the Month: ");
                            p = int.TryParse(Console.ReadLine(), out t);
                            if (p)
                            {
                                employees[i].Date.Month = t;
                                Console.Write("Enter the Year: ");
                                p = int.TryParse(Console.ReadLine(), out t);
                                if (p)
                                    employees[i].Date.Year = t;
                                else
                                {
                                    Console.WriteLine("Invalid Input Enter Data Again!");
                                    p = false;
                                }
                            }
                            else
                            {
                                Console.WriteLine("Invalid Input Enter Data Again!");
                                p = false;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Invalid Input Enter Data Again!");
                            p = false;
                        }
                    } while (!p);
                    Console.WriteLine();
                }
            }


            
        }

        #endregion

        #region Printing Array 

        public static void DisplayEmployees(Employee[] employee)
        {
            if (!(employee == null) && employee.Length != 0)
            {
                for (int i = 0; i < employee.Length; i++)
                {
                    Console.WriteLine($"Emplyee{i + 1} Data:-");
                    Console.WriteLine(employee[i]);
                    Console.WriteLine();
                }
            }
            else
            {
                Console.WriteLine("There is No Emplyee!!");
            }
        }


        #endregion

        #region Sorting Array

        public int CompareTo(object? obj)
        {
            Employee cur = obj as Employee;

            if (Date.Year > cur.Date.Year)
            {
                return -1;
            }
            else if (Date.Year < cur.Date.Year)
            {
                return 1;
            }
            else
            {
                if (Date.Month > cur.Date.Month)
                {
                    return -1;
                }
                else if (Date.Month < cur.Date.Month)
                {
                    return 1;
                }
                else
                {
                    if (Date.Day > cur.Date.Day)
                    {
                        return -1;
                    }
                    else if (Date.Day < cur.Date.Day)
                    {
                        return 1;
                    }
                    else
                    {
                        return 0; //Equal Each other
                    }
                }
            }
        }

        public static void SortHiring(Employee[] employee)
        {
            if (employee != null)
            {
                Array.Sort(employee);
            }
        }


        #endregion
    }
}
