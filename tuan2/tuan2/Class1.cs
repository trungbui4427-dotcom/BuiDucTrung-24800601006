using System;
using System.Collections.Generic;
using System.Text;

namespace tuan2
{
    internal class Student
    {
        private int id;
        private string name = string.Empty;
        private int age;

        // Constructor
        public Student()
        {
        }

        public Student(int id, string name, int age)
        {
            Id = id;
            Name = name;
            Age = age;
        }

        public int Id { get => id; set => id = value; }
        public string Name { get => name; set => name = value; }
        public int Age { get => age; set => age = value; }

        // METHOD
     
        public void Xuat()
        {
            Console.WriteLine($"ID: {id} | Tên: {name} | Tuổi: {age}");
        }
    }
}
