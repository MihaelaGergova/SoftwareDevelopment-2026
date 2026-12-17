using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentsREgistration
{
    public class Student
    {
        private int id;
        private string name;
        private int age;
        private int grade;
        private double averageScore;
        private decimal fee;
        private bool hasScholarship;
        private char classLetter;
        private DateTime birthDate;

        public int Id
        {
            get { return id; }
        }

        public string Name
        {
            get { return name; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("Името не може да бъде празно.");
                }
                name = value.Trim();
            }
        }

        public int Age
        {
            get { return age; }
            set
            {
                if (value < 6 || value > 20)
                {
                    throw new ArgumentOutOfRangeException("Възрастта трябва да е между 6 и 20.");
                }
                age = value;
            }
        }

        public int Grade
        {
            get { return grade; }
            set
            {
                if (value < 1 || value > 12)
                {
                    throw new ArgumentOutOfRangeException("Класът трябва да е между 1 и 12.");
                }
                grade = value;
            }
        }

        public double AverageScore
        {
            get { return averageScore; }
            set
            {
                if (value < 2.00 || value > 6.00)
                {
                    throw new ArgumentOutOfRangeException("Средният успех трябва да е между 2.00 и 6.00.");
                }
                averageScore = value;
            }
        }

        public decimal Fee
        {
            get { return fee; }
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException("Таксата не може да е отрицателна.");
                }
                fee = value;
            }
        }

        public bool HasScholarship
        {
            get { return hasScholarship; }
            set { hasScholarship = value; }
        }

        public char ClassLetter
        {
            get { return classLetter; }
            set
            {
                if (!char.IsLetter(value))
                {
                    throw new ArgumentException("Паралелката трябва да е буква.");
                }
                classLetter = char.ToUpper(value);
            }
        }

        public DateTime BirthDate
        {
            get { return birthDate; }
            set
            {
                if (value.Date > DateTime.Today)
                {
                    throw new ArgumentOutOfRangeException("Датата на раждане не може да е в бъдещето.");
                }
                birthDate = value;
            }
        }

        public Student(int id, string name)
        {
            if (id <= 0)
            {
                throw new ArgumentOutOfRangeException("Id трябва да е положително число.");
            }

            this.id = id;
            Name = name;
        }

        public void PrintInfo()
        {
            Console.WriteLine("Id: " + Id);
            Console.WriteLine("Име: " + Name);
            Console.WriteLine("Възраст: " + Age);
            Console.WriteLine("Клас: " + Grade);
            Console.WriteLine("Среден успех: " + AverageScore.ToString("F2"));
            Console.WriteLine("Такса: " + Fee.ToString("F2"));
            Console.WriteLine("Стипендия: " + (HasScholarship ? "Да" : "Не"));
            Console.WriteLine("Паралелка: " + ClassLetter);
            Console.WriteLine("Дата на раждане: " + BirthDate.ToString("dd.MM.yyyy"));
        }
    }
}