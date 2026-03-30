using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zadacha5._2
{
    public class Student
    {
        public string name;
        public int age;

        public Student() : this("Иван", 18)
        {
        }

        public Student(string name) : this(name, 18)
        {
        }

        public Student(string name, int age)
        {
            this.name = name;
            this.age = age;
        }

        public string PrintInfo()
        {
            return $"Имя: {name}, Возраст: {age}";
        }
    }
}