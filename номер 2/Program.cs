using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace номер_2
{
    public class Student
    {
        public string Name;
        public int Age;
        public string Group;
        public double AverageGrade;

        private static int totalStudents;

        public Student() :this("Неизвестно", 18, "Не определена", 0.0)
        { 

        }
        public Student(string name) : this(name, 18, "Не определена", 0.0)
        {

        }
        public Student(string name, int age) : this(name, age, "Не определена", 0.0)
        {

        }
        public Student(string name, int age, string group, double averagegrade)
        {
            Name = name;
            Age = age;
            Group = group;
            AverageGrade = averagegrade;
            totalStudents++;
        }
        public static int GetTotalStudents()
        {
            return totalStudents;
        }
        public void PrintInfo()
        {
            Console.WriteLine($"Имя:{Name}, Возраст:{Age}, Группа:{Group}, Средний балл:{AverageGrade},");
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            Student s1 = new Student();
            Student s2 = new Student("Марсель");
            Student s3 = new Student("Лиза",17);
            Student s4 = new Student("Дага", 17,"223СИС", 2.3);
            Console.WriteLine(Student.GetTotalStudents());
        }
    }
}
