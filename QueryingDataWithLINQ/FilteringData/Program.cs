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
// Filtering Data
//

static void GetActiveStudents(AppDbContext context)
{
    Console.WriteLine("Filtering Data");
    Console.WriteLine("=============================");
    Console.WriteLine();

    var query= context.Students.Where(s => s.Status == "Active").OrderBy(s => s.StudentId);

    Console.WriteLine("Preview SQL using ToQueryString():");
    Console.WriteLine("----------------------------------");
    Console.WriteLine(query.ToQueryString());
    Console.WriteLine();

    Console.WriteLine("Preview SQL using Logging:");
    Console.WriteLine("----------------------------------");
    var students = query.ToList();
    Console.WriteLine();

    // Print results
    Console.WriteLine("\nActive Students:");
    Console.WriteLine("----------------");

    foreach (var student in students)
    {
        Console.WriteLine($"{student.StudentId} - {student.FirstName} {student.LastName}");
    }

    Console.WriteLine();
    Console.WriteLine($"Total Active Students: {students.Count}");

    Console.WriteLine();
    Console.WriteLine(new string('=', 70)); // creates a string of 70 = characters in a row (like ======...======)
    Console.WriteLine();
}

GetActiveStudents(context);


