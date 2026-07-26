using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrainingCenter.Entities
{

    // ==========================================================
    // Course Entity Class
    // ----------------------------------------------------------
    // This class represents the Courses table in the database.
    //
    // Each object created from this class represents one row
    // inside the Courses table.
    //
    // Example:
    // CourseId = 1
    // Title    = "C# Fundamentals"
    // Price    = 99.99
    // ==========================================================

    // partial here will let you exstend this class in another file while being in the same class

    public partial class Course
    {
        // ------------------------------------------------------
        // Primary Key
        // ------------------------------------------------------
        // Unique identity for each course.
        // Usually auto-incremented by SQL Server.
        //
        // Example:
        // 1, 2, 3, 4...
        // ------------------------------------------------------
        public int CourseId { get; set; }

        // ------------------------------------------------------
        // Course Title
        // ------------------------------------------------------
        // Name of the course shown to students.
        //
        // Examples:
        // "C# Fundamentals"
        // "ASP.NET Core Web API"
        // ------------------------------------------------------
        public string Title { get; set; } = null!;

        // ------------------------------------------------------
        // Course Code
        // ------------------------------------------------------
        // Unique short code used internally.
        //
        // Examples:
        // CSH101
        // API205
        // SQL300
        // ------------------------------------------------------
        public string Code { get; set; } = null!;

        // ------------------------------------------------------
        // Description
        // ------------------------------------------------------
        // Optional summary of the course.
        //
        // Nullable (?) means it can contain null.
        // Some courses may not have description yet.
        // ------------------------------------------------------
        public string? Description { get; set; }

        // ------------------------------------------------------
        // Price
        // ------------------------------------------------------
        // Cost of the course.
        //
        // Decimal is used for money values.
        //
        // Examples:
        // 49.99
        // 100.00
        // ------------------------------------------------------
        public decimal Price { get; set; }

        // ------------------------------------------------------
        // Level
        // ------------------------------------------------------
        // Difficulty level of the course.
        //
        // Examples:
        // Beginner
        // Intermediate
        // Advanced
        // ------------------------------------------------------
        public string Level { get; set; } = null!;

        // ------------------------------------------------------
        // DurationHours
        // ------------------------------------------------------
        // Total number of course hours.
        //
        // Example:
        // 20 = twenty hours
        // ------------------------------------------------------
        public int DurationHours { get; set; }

        // ------------------------------------------------------
        // CreatedAt
        // ------------------------------------------------------
        // Date when the course record was created.
        //
        // Example:
        // 2026-04-20
        // ------------------------------------------------------
        public DateTime CreatedAt { get; set; }

        // ------------------------------------------------------
        // PublishedAt
        // ------------------------------------------------------
        // Date when course became publicly available.
        //
        // Nullable (?) means:
        // If still draft → null
        // ------------------------------------------------------
        public DateTime? PublishedAt { get; set; }

        // ------------------------------------------------------
        // Status
        // ------------------------------------------------------
        // Current course state.
        //
        // Examples:
        // Draft
        // Active
        // Archived
        // Closed
        // ------------------------------------------------------


        public string Status { get; set; } = null!;

        // ------------------------------------------------------
        // Foreign Key
        // ------------------------------------------------------
        // Links this course to its instructor.
        //
        // Example:
        // InstructorId = 5
        // means instructor with ID 5 teaches this course.
        // ------------------------------------------------------
        public int InstructorId { get; set; }

        // ======================================================
        // Navigation Properties
        // ------------------------------------------------------
        // These properties represent relationships between tables.
        // ======================================================

        // ------------------------------------------------------
        // Enrollments Relationship
        // ------------------------------------------------------
        // One course can have many enrollments.
        //
        // Example:
        // Course "C#" may have 100 students enrolled.
        // ------------------------------------------------------

        // We use this ti implement the one-to-many relationship between Course and Enrollment.
        public virtual ICollection<Enrollment> Enrollments { get; set; }
            = new List<Enrollment>();

        // ------------------------------------------------------
        // Instructor Relationship
        // ------------------------------------------------------
        // Each course belongs to one instructor.
        //
        // Example:
        // Course.Instructor.FullName
        // ------------------------------------------------------

        // We use this to implement the many-to-one relationship between Course and Instructor.
        /*
            This is a navigation property — it represents the relationship to the related entity, not an actual database column.

            Instructor Instructor — means "this entity (e.g. a Course) is linked to one Instructor." EF uses this to let you write course.Instructor.FirstName instead of manually joining tables.
            virtual — enables lazy loading (EF can load this related data automatically when you access it, instead of loading it upfront). Only works if lazy loading is set up; otherwise it's just ignored/decorative.
            = null! — same as before, silences the nullable warning. In reality EF will populate it via .Include() or lazy loading, so it won't actually be null when you use it correctly.

            In short: this property isn't stored in the table itself — it's how EF represents the foreign key relationship as an object you can navigate through in C#. 
        */
        public virtual Instructor Instructor { get; set; } = null!;
    }

}
