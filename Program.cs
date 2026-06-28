using System;

namespace MethodsAndObjectsAssignment
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Create a new Employee object and set its properties.
            Employee employee = new Employee()
            {
                FirstName = "Brij",
                LastName = "Student",
                Id = 1
            };

            // Call the inherited SayName() method from the Person class.
            employee.SayName();

            // End of program
            Console.WriteLine("Press Enter to exit.");
            Console.ReadLine();
        }
    }
}
