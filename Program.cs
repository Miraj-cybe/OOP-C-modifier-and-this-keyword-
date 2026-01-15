using System;
namespace ConsoleApp1
{
    class Student
    {
        public string name;
        public readonly int age;

        public Student(int age) //constructor
        {
            this.age = age; //this.age = class variable and age = constructor parameter
        }
    }
    class Program
    {
        static void Main(string[] args)
        {
Student s1 = new Student(21); //age initialized through constructor
s1.name = "Miraj";
//s1.age = 21;  Error: Cannot assign to 'age' because it is readonly

            Console.WriteLine(" Name: " + s1.name + " " + "Age: " + s1.age);
        }
    }
}