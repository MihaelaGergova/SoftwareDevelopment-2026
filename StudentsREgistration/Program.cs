using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentsREgistration
{
    internal class Program
    {
        private static int nextId = 1;

        static void Main()
        {
            Student student = null;

            while (student == null)
            {
                try
                {
                    Console.Write("Име: ");
                    string name = Console.ReadLine();
                    student = new Student(nextId, name);
                    nextId++;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Възраст: ");
                    student.Age = int.Parse(Console.ReadLine());
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Клас: ");
                    student.Grade = int.Parse(Console.ReadLine());
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Среден успех: ");
                    string text = Console.ReadLine().Replace(',', '.');
                    student.AverageScore = double.Parse(text, CultureInfo.InvariantCulture);
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Такса: ");
                    string text = Console.ReadLine().Replace(',', '.');
                    student.Fee = decimal.Parse(text, CultureInfo.InvariantCulture);
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Стипендия (да/не): ");
                    string text = Console.ReadLine().Trim().ToLower();
                    if (text == "да")
                    {
                        student.HasScholarship = true;
                        break;
                    }
                    if (text == "не")
                    {
                        student.HasScholarship = false;
                        break;
                    }
                    throw new ArgumentException("Въведете да/не.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Паралелка: ");
                    string text = Console.ReadLine();
                    if (string.IsNullOrEmpty(text) || text.Length != 1)
                    {
                        throw new ArgumentException("Въведете една буква.");
                    }
                    student.ClassLetter = text[0];
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
            }

            while (true)
            {
                try
                {
                    Console.Write("Дата на раждане (dd.MM.yyyy): ");
                    student.BirthDate = DateTime.ParseExact(
                        Console.ReadLine(),
                        "dd.MM.yyyy",
                        CultureInfo.InvariantCulture
                    );
                    break;
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Грешка: " + ex.Message);
                }
            }

            Console.WriteLine();
            student.PrintInfo();
        }
    }
}