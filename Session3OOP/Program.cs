namespace Session3OOP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] employee = Employee.CraeteEmployees(2);
            Employee.InsertData(employee);
            Console.Clear();
            Employee.SortHiring(employee);
            Employee.DisplayEmployees(employee);
        }
    }
}
