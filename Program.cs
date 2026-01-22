using LINGpro.Models;

List<Student> students = new List<Student>
{
    new Student { Id = 1, Name = "Divine", Age = 25, Course = "Math", Score = 85 },
    new Student { Id = 2, Name = "John", Age = 22, Course = "Physics", Score = 70 },
    new Student { Id = 3, Name = "Sarah", Age = 24, Course = "Math", Score = 90 },
    new Student { Id = 4, Name = "Mike", Age = 21, Course = "Chemistry", Score = 65 },
    new Student { Id = 5, Name = "Anna", Age = 23, Course = "Physics", Score = 95 }
};


var highScorers = students
    .Where(s => s.Score > 80);

Console.WriteLine("Students with score above 80:");
foreach (var s in highScorers)
{
    Console.WriteLine($"{s.Name} - {s.Score}");
}

var ordered = students.OrderBy(s => s.Name);

Console.WriteLine("\nStudents ordered by name:");
foreach (var s in ordered)
{
    Console.WriteLine(s.Name);
}

var namesAndCourses = students.Select(s => new
{
    s.Name,
    s.Course
});

Console.WriteLine("\nNames and Courses:");
foreach (var s in namesAndCourses)
{
    Console.WriteLine($"{s.Name} - {s.Course}");
}

var grouped = students.GroupBy(s => s.Course);

Console.WriteLine("\nStudents grouped by course:");

foreach (var group in grouped)
{
    Console.WriteLine($"\nCourse: {group.Key}");

    foreach (var student in group)
    {
        Console.WriteLine(student.Name);
    }
}
