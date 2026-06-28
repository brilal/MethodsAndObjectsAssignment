namespace MethodsAndObjectsAssignment
{
    // Employee inherits from Person, meaning it gets FirstName, LastName, and SayName().
    public class Employee : Person
    {
        // Additional property unique to Employee.
        public int Id { get; set; }
    }
}
