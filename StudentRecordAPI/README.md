# Entity Framework Core and REST API Questions

## 1. What is an ORM?

An ORM means **Object-Relational Mapper**.

It is a tool that helps your C# classes work with a database without writing raw SQL all the time.

Instead of writing SQL manually, you can work with normal C# objects, and the ORM converts your actions into database commands.

## What EF Core Does

EF Core means **Entity Framework Core**.

It is the ORM used in many .NET applications. EF Core helps you:

- Create database tables from C# classes
- Add records to the database
- Read records from the database
- Update records
- Delete records
- Manage relationships between tables
- Track changes made to objects

## Why EF Core Saves Time Compared to Raw SQL

EF Core saves time because you do not need to write SQL for every database operation.

For example, instead of manually writing SQL to insert, update, delete, or select data, you can use C# methods and EF Core will generate the SQL behind the scenes.

It also reduces repeated code, helps prevent many common SQL mistakes, and makes your code easier to maintain.

---

## 2. What is the difference between DbContext and DbSet<T>?

## DbContext

`DbContext` represents the connection between your C# application and the database.

It is the main class EF Core uses to communicate with the database.

The `DbContext` is responsible for:

- Connecting to the database
- Tracking changes made to objects
- Saving changes to the database
- Managing database tables through `DbSet<T>`

In simple terms, `DbContext` is like the main manager of your database operations.

## DbSet<T>

`DbSet<T>` represents a specific table in the database.

For example, if you have a `Student` class, then `DbSet<Student>` represents the Students table.

The `DbSet<T>` is used to:

- Add records
- Read records
- Update records
- Delete records

## Simple Difference

`DbContext` represents the whole database connection and manages database work.

`DbSet<T>` represents one table inside that database.

---

## 3. What does a migration do?

A migration records changes you make to your C# models so those changes can be applied to the database structure.

For example, if you create a new class, add a new property, or remove a property, a migration helps EF Core update the database table to match your code.

A migration can:

- Create a new table
- Add a new column
- Remove a column
- Rename a column
- Update relationships between tables

## Why run two separate commands?

You run two commands because they do two different jobs.

## Add Migration

The migration add command creates a migration file.

This file describes the database changes that need to happen.

It does not update the database immediately.

## Database Update

The database update command applies the migration to the actual database.

This is the command that really changes the database structure.

## Simple Explanation

The first command prepares the database changes.

The second command applies those changes to the database.

---

## 4. What happens if you forget to call SaveChanges() after adding or changing a record?

If you forget to call `SaveChanges()`, the changes will not be saved to the database.

EF Core may track the changes temporarily in memory, but they will be lost when the program stops or the request ends.

For example, if you add a new student but do not call `SaveChanges()`, the student will not actually be inserted into the database.

In simple terms, `SaveChanges()` is the command that confirms and saves your changes permanently.

---

## 5. What does REST mean?

REST means **Representational State Transfer**.

It is a style used for building web APIs.

A REST API allows different applications to communicate using HTTP.

In REST, resources are usually represented using URLs.

For example:

- `/students`
- `/students/5`
- `/products`
- `/orders`

Each URL represents a resource, and HTTP methods are used to decide what action should happen.

## Four Common HTTP Methods Used in REST

| HTTP Method | Purpose |
|---|---|
| GET | Used to retrieve or read data |
| POST | Used to create new data |
| PUT | Used to update existing data |
| DELETE | Used to remove data |

## Simple Explanation

`GET` reads data.

`POST` creates data.

`PUT` updates data.

`DELETE` removes data.

---

## 6. When should your API return 201 Created instead of 200 OK?

An API should return **201 Created** when a new resource has been successfully created.

For example, when a user sends a request to create a new student, product, or order, the API should return `201 Created` if the creation was successful.

`201 Created` tells the client that the request worked and a new record now exists.

## When should your API return 204 No Content?

An API should return **204 No Content** when the request was successful but there is no response body to return.

This is commonly used after deleting a record successfully.

For example, if a student is deleted successfully, the API can return `204 No Content` because there is nothing else to send back.

## Simple Difference

`201 Created` means something new was created successfully.

`200 OK` means the request was successful and usually returns data.

`204 No Content` means the request was successful but there is no data to return.
