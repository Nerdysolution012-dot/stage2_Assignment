using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace StudentRecordAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeededData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Departments",
                columns: new[] { "Id", "Code", "Name" },
                values: new object[,]
                {
                    { 1, "CSC", "Computer Science" },
                    { 2, "BUS", "Business Administration" },
                    { 3, "ENG", "Engineering" }
                });

            migrationBuilder.InsertData(
                table: "Courses",
                columns: new[] { "Id", "Credits", "DepartmentId", "Title" },
                values: new object[,]
                {
                    { 1, 3, 1, "Introduction to Programming" },
                    { 2, 4, 1, "Database Systems" },
                    { 3, 3, 2, "Business Management" },
                    { 4, 3, 2, "Financial Accounting" },
                    { 5, 4, 3, "Engineering Mathematics" },
                    { 6, 2, 3, "Technical Drawing" }
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "Age", "DepartmentId", "Email", "EnrolmentDate", "FullName" },
                values: new object[,]
                {
                    { 1, 20, 1, "amina.yusuf@example.com", new DateTime(2025, 9, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "Amina Yusuf" },
                    { 2, 22, 3, "chinedu.okafor@example.com", new DateTime(2024, 9, 12, 0, 0, 0, 0, DateTimeKind.Unspecified), "Chinedu Okafor" },
                    { 3, 19, 2, "fatima.bello@example.com", new DateTime(2025, 9, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "Fatima Bello" },
                    { 4, 24, 1, "david.adewale@example.com", new DateTime(2023, 9, 11, 0, 0, 0, 0, DateTimeKind.Unspecified), "David Adewale" }
                });

            migrationBuilder.InsertData(
                table: "Enrollments",
                columns: new[] { "Id", "CourseId", "EnrollmentDate", "Grade", "StudentId" },
                values: new object[,]
                {
                    { 1, 1, new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "A", 1 },
                    { 2, 2, new DateTime(2025, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 1 },
                    { 3, 5, new DateTime(2024, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "B", 2 },
                    { 4, 6, new DateTime(2024, 9, 20, 0, 0, 0, 0, DateTimeKind.Unspecified), "A", 2 },
                    { 5, 3, new DateTime(2025, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3 },
                    { 6, 4, new DateTime(2025, 9, 22, 0, 0, 0, 0, DateTimeKind.Unspecified), null, 3 },
                    { 7, 1, new DateTime(2023, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "B", 4 },
                    { 8, 2, new DateTime(2023, 9, 18, 0, 0, 0, 0, DateTimeKind.Unspecified), "A", 4 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Enrollments",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Courses",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Students",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Departments",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
