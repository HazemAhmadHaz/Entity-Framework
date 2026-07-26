# 🧱 Entity Framework Core Fundamentals

> Upgrade Your Data Layer — Don't Just Write Queries.

**Platform:** ProgrammingAdvices.com
**Progress:** 59% Complete
**Prerequisites:** SQL, ADO.NET, general backend development experience

---

## 📋 About

This course is a transition from manual ADO.NET data access to professional,
scalable data-layer engineering with Entity Framework Core. It doesn't teach
shortcuts — it goes into how EF Core works internally (change tracking, the
LINQ → SQL translation pipeline, the SaveChanges pipeline) as well as how to
use it correctly in real systems.

**EF Core vs ADO.NET:** ADO.NET still has its place (full SQL control,
high-performance/critical paths), but most real systems are bottlenecked by
maintainability and development speed rather than raw query speed — so
professional teams lean on EF Core for the bulk of the system and drop to raw
SQL only when it's truly needed.

## 🎯 Learning Outcomes

By the end of this course:

- Design clean entity models for real systems
- Understand how EF Core translates LINQ into SQL
- Work correctly with `DbContext` and `DbSet`
- Control change tracking and entity states
- Build and load relationships between entities
- Implement CRUD operations professionally (including async patterns)
- Manage database changes using migrations
- Debug and inspect generated SQL
- Decide when to use EF Core vs. raw SQL

## 🛠️ Project Built in This Course

A **Course Management System**, covering:

- Students
- Courses
- Enrollments
- Departments

Applying relationships, queries, migrations, and real data operations
end-to-end.

## 🧑‍💻 Who It's For

✅ Developers who completed the full programming roadmap
✅ Developers who already understand SQL and ADO.NET
✅ Backend developers preparing for ASP.NET Core
✅ Serious learners who want to understand EF Core internally

❌ Not a beginner EF course, not "just CRUD," not ORM magic without explanation

## 🎓 Certification

Professional Certificate of Completion — demonstrates the ability to design
and implement professional data layers with EF Core, replace manual ADO.NET
code with scalable solutions, write optimized queries, and avoid common
performance/design mistakes.

---

## 📚 Curriculum

### Module 1 — From ADO.NET to EF Core 🔥 (Critical Foundation)
- The Problem with Traditional Data Access
- What is ORM? (From Tables to Objects)
- Introduction to Entity Framework Core
- EF Core as a Translator (LINQ → SQL)
- EF Core as a Query Builder, Not Executor
- How EF Core Works Internally
- EF Core as a State Machine (Change Tracker)
- EF Core Does NOT Execute Your Code (SQL Does)
- EF Core is NOT the Database (Biggest Misconception)
- EF Core vs ADO.NET (When to Use Each)
- EF Core in Architecture
- EF Core Performance, History, LTS, why EF Core 8 is used in this course

### Module 2 — Environment Setup
- Installing Visual Studio (2026)
- Choosing the Database for This Course
- Installing SQL Server Express & SSMS
- Installing Entity Framework Core

### Module 3 — Code First or Database First
- Code First vs Database First
- When to Use Each Approach
- Why the Course Starts with Database First
- How EF Core Reads an Existing Database (Scaffolding)
- Running Scaffolding Step-by-Step

### Module 4 — Database First (Starting Point 🔥)
- Creating and Seeding the `TrainingCenterDB` in SSMS
- Understanding the `TrainingCenterDB` Design (Schema, Relationships, Constraints)

### Module 5 — Connecting EF to an Existing Database
- Tables vs Entities & Creating Entity Classes
- Creating `DbContext`
- Registering `DbContext` and Connecting to SQL Server
- Retrieve & Print Data

### Module 6 — Tracing and Logging Queries
- Tracing and Logging Queries in EF Core

### Module 7 — Querying Data with LINQ
- LINQ Review & Deferred Execution
- Filtering, `First`/`FirstOrDefault`/`Single`/`SingleOrDefault`
- `Find()` vs `FirstOrDefault()`
- Projection (`Select`), Sorting, `Where` + `Select` + `OrderBy`
- `Any()` / `All()`
- Aggregations (`Count`, `Sum`, `Average`), `Min()` / `Max()`
- `Distinct` + `GroupBy`, `HAVING` with `GroupBy`
- Loading Related Data (`Include`) + the N+1 Problem
- `Include` vs Projection, `Include()` vs `ThenInclude()`
- Join Types & Join Queries in EF Core, Left Joins
- `SelectMany()`, Subqueries
- Pagination (`Skip` & `Take`)

### Module 8 — Change Tracking (Critical)
- What is Change Tracking
- Entity States (Detached, Unchanged, Modified, Added, Deleted)
- How EF Core Detects Property Changes Internally
- `AutoDetectChangesEnabled` vs Manual Detection
- Tracking vs `AsNoTracking()` for read-only queries

### Module 9 — CRUD Operations (On Existing DB)
- Reading, Updating, and Deleting Data
- Updating Detached Entities in Real APIs
- Insert vs Update vs Attach vs Entry State Control
- `SaveChanges()` Pipeline Internals
- Async Operations (`SaveChangesAsync`)
- Why `SaveChanges` in Loops Is Dangerous
- Bulk Operations & Performance Optimization
- Batch Updates vs Real EF Tracking Updates
- Change Tracker Memory Problems & Long-Lived `DbContext`
- Common Change Tracking Mistakes in Real Projects

### Module 10 — Transactions in EF Core
- All-or-Nothing Updates with Transactions

### Module 11 — Relationship Loading Strategies 🔥
- Lazy Loading vs Eager Loading
- Configuring Lazy Loading (Full Working Example)
- Explicit Loading vs Lazy Loading vs Eager Loading

---

## 📌 Notes

- 🔥 marks modules/lessons flagged as critical or high-importance.
- Course targets **.NET 8 (LTS)** and **EF Core 8** deliberately, rather than the latest version.
