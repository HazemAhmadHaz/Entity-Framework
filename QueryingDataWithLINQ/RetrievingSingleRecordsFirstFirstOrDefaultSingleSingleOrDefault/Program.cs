using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TrainingCenter.Data;


IConfiguration configuration =
    new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", false, true)
        .Build();

string? connectionString =
    configuration.GetConnectionString("DefaultConnection");


if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Connection string not found.");
    return;
}

var options =
    new DbContextOptionsBuilder<AppDbContext>()
        .UseSqlServer(connectionString)
        .LogTo(Console.WriteLine, LogLevel.Information)
        .EnableSensitiveDataLogging()
        .Options;

using var context = new AppDbContext(options);

if (!context.Database.CanConnect())
{
    Console.WriteLine("Could not connect.");
    return;
}

Console.WriteLine("Connected successfully.");
Console.WriteLine();

// ----------------------------------------------------------- //

//
// First
//
static void RetriveTheFirstMatchingRow(AppDbContext context)
{
    Console.WriteLine(" First ");
    Console.WriteLine("=============================");
    Console.WriteLine();

    var query = context.Students.Where(s => s.Status == "Active").OrderBy(s => s.StudentId);

    Console.WriteLine("Preview SQL using ToQueryString():");
    Console.WriteLine("----------------------------------");
    Console.WriteLine(query.ToQueryString());
    Console.WriteLine();

    Console.WriteLine("Preview SQL using Logging:");
    Console.WriteLine("----------------------------------");

    var student = query.First();

    Console.WriteLine("\nFirst Active Student:");
    Console.WriteLine($"{student.StudentId} - {student.FirstName} {student.LastName}");

    Console.WriteLine();
    Console.WriteLine(new string('=', 70)); // creates a string of 70 = characters in a row (like ======...======)
    Console.WriteLine();
}

RetriveTheFirstMatchingRow(context);

//
// FirstOrDefault
//
static void IsThereAnyMatchingRow(AppDbContext context)
{
    Console.WriteLine(" FirstOrDefault ");
    Console.WriteLine("=============================");
    Console.WriteLine();

    var query = context.Students.Where(s => s.Status == "Active").OrderBy(s => s.StudentId);

    Console.WriteLine("Preview SQL using ToQueryString():");
    Console.WriteLine("----------------------------------");
    Console.WriteLine(query.ToQueryString());
    Console.WriteLine();

    Console.WriteLine("Preview SQL using Logging:");
    Console.WriteLine("----------------------------------");

    var student = query.FirstOrDefault();

    if (student == null)
    {
        Console.WriteLine("\nNo student found.");
    }
    else
    {
        Console.WriteLine("\nStudent Found:");
        Console.WriteLine($"{student.StudentId} - {student.FirstName} {student.LastName}");
    }
    Console.WriteLine();
    Console.WriteLine(new string('=', 70)); // creates a string of 70 = characters in a row (like ======...======)
    Console.WriteLine();
}

IsThereAnyMatchingRow(context);


//
// Single
//
static void RetriveTheSingleMatchingRow(AppDbContext context)
{
    Console.WriteLine(" Single ");
    Console.WriteLine("=============================");
    Console.WriteLine();

    var query = context.Courses.Where(c => c.Code == "EF-101");

    Console.WriteLine("Preview SQL using ToQueryString():");
    Console.WriteLine("----------------------------------");
    Console.WriteLine(query.ToQueryString());
    Console.WriteLine();

    Console.WriteLine("Preview SQL using Logging:");
    Console.WriteLine("----------------------------------");

    var course = query.Single();

    Console.WriteLine("\nCourse Found:");
    Console.WriteLine($"{course.CourseId} - {course.Code} - {course.Title}");

    Console.WriteLine();
    Console.WriteLine(new string('=', 70)); // creates a string of 70 = characters in a row (like ======...======)
    Console.WriteLine();
}

RetriveTheSingleMatchingRow(context);

//
// Single
//
static void RetriveTheSingleMatchingRowIfFound(AppDbContext context)
{
    Console.WriteLine(" Single ");
    Console.WriteLine("=============================");
    Console.WriteLine();

    var query = context.Courses.Where(c => c.Code == "EF-101");

    Console.WriteLine("Preview SQL using ToQueryString():");
    Console.WriteLine("----------------------------------");
    Console.WriteLine(query.ToQueryString());
    Console.WriteLine();

    Console.WriteLine("Preview SQL using Logging:");
    Console.WriteLine("----------------------------------");

    var course = query.SingleOrDefault();

    if (course == null)
    {
        Console.WriteLine("\nNo course found.");
    }
    else
    {
        Console.WriteLine("\nCourse Found:");
        Console.WriteLine($"{course.CourseId} - {course.Code} - {course.Title}");
    }

    Console.WriteLine();
    Console.WriteLine(new string('=', 70)); // creates a string of 70 = characters in a row (like ======...======)
    Console.WriteLine();
}

RetriveTheSingleMatchingRowIfFound(context);