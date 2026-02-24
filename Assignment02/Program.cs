using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;

class Student
{
    public int StudentID { get; set; }
    public string Name { get; set; }
    public string Course { get; set; }
    public int Grade { get; set; }

    public Student(int studentID, string name, string course, int grade)
    {
        StudentID = studentID;
        Name = name;
        Course = course;
        Grade = grade;
    }

    public override string ToString() => $"{StudentID},{Name},{Course},{Grade}";
}


class Program
{
    static void Main(string[] args)
    {
        var students = new List<Student>
        {
            new Student(101, "John", "BSIT", 89),
            new Student(102, "Maria", "BSCS", 92),
            new Student(103, "Paul", "BSIT", 75),
            new Student(104, "Ana", "BSCS", 85),
            new Student(105, "Mark", "BSIT", 90)
        };

        var filePath = "students.txt";

        using (var writer = new StreamWriter(filePath))
        {
            foreach (var s in students)
                writer.WriteLine(s.ToString());
        }

        Console.WriteLine($"Saved {students.Count} student records to '{filePath}'.\n");


        var lines = File.ReadAllLines(filePath);
        var studentList = lines.Select(line =>
        {
            var parts = line.Split(',', StringSplitOptions.TrimEntries);
            return new Student(int.Parse(parts[0]), parts[1], parts[2], int.Parse(parts[3]));
        }).ToList();



        Console.WriteLine("Students with Grade > 85");
        var highGrades = studentList.Where(s => s.Grade > 85);
        foreach (var s in highGrades)
            Console.WriteLine($"{s.Name} - {s.Grade}");

        Console.WriteLine("\nSorted by Grade (Descending)");
        var sortedDesc = studentList.OrderByDescending(s => s.Grade);
        foreach (var s in sortedDesc)
            Console.WriteLine($"{s.Name} - {s.Grade}");

        Console.WriteLine("\nStudent Names (projection)");
        var names = studentList.Select(s => s.Name);
        foreach (var n in names)
            Console.WriteLine(n);

        var average = studentList.Average(s => s.Grade);
        Console.WriteLine($"\nAverage Grade: {average:F2}");
    }
}
