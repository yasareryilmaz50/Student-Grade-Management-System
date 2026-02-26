using System;
using System.Collections.Generic;
using System.Linq;

class Student
{
    public string Name { get; set; }
    public List<int> Grades { get; set; }

    public Student(string name)
    {
        Name = name;
        Grades = new List<int>();
    }

    public double CalculateAverage()
    {
        if (Grades.Count == 0)
            return 0;

        return Grades.Average();
    }
}

class Program
{
    static List<Student> students = new List<Student>();

    static void Main()
    {
        while (true)
        {
            Console.WriteLine("\n--- Öğrenci Not Sistemi ---");
            Console.WriteLine("1- Öğrenci Ekle");
            Console.WriteLine("2- Not Ekle");
            Console.WriteLine("3- Öğrencileri Listele");
            Console.WriteLine("4- Çıkış");
            Console.Write("Seçiminiz: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    AddStudent();
                    break;
                case "2":
                    AddGrade();
                    break;
                case "3":
                    ListStudents();
                    break;
                case "4":
                    return;
                default:
                    Console.WriteLine("Geçersiz seçim!");
                    break;
            }
        }
    }

    static void AddStudent()
    {
        Console.Write("Öğrenci adı: ");
        string name = Console.ReadLine();

        students.Add(new Student(name));
        Console.WriteLine("Öğrenci eklendi.");
    }

    static void AddGrade()
    {
        Console.Write("Öğrenci adı: ");
        string name = Console.ReadLine();

        Student student = students.Find(s => s.Name == name);

        if (student == null)
        {
            Console.WriteLine("Öğrenci bulunamadı.");
            return;
        }

        Console.Write("Not girin: ");
        int grade = int.Parse(Console.ReadLine());

        student.Grades.Add(grade);
        Console.WriteLine("Not eklendi.");
    }

    static void ListStudents()
    {
        foreach (var student in students)
        {
            Console.WriteLine($"\nAd: {student.Name}");
            Console.WriteLine($"Notlar: {string.Join(", ", student.Grades)}");
            Console.WriteLine($"Ortalama: {student.CalculateAverage():F2}");
        }
    }
}