using System;

namespace MethodsAndObjectsAssignment
{
    // This class represents a person with a first and last name.
    public class Person
    {
        // Two string properties to store the person's name.
        public string FirstName { get; set; }
        public string LastName { get; set; }

        // This method prints the full name to the console.
        public void SayName()
        {
            Console.WriteLine("Name: " + FirstName + " " + LastName);
        }
    }
}
