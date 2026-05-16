using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814

namespace StudentManagement.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Students",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FirstName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    LastName = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    DateOfBirth = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Course = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    EnrollmentDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GPA = table.Column<double>(type: "float", nullable: false),
                    PhoneNumber = table.Column<string>(type: "nvarchar(15)", maxLength: 15, nullable: true),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Students", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Students",
                columns: new[] { "Id", "FirstName", "LastName", "Email", "DateOfBirth", "Course", "EnrollmentDate", "GPA", "PhoneNumber", "IsActive" },
                values: new object[,]
                {
                    { 1, "Aarav",  "Sharma", "aarav.sharma@student.edu",  new DateTime(2002, 4, 15), "Computer Science",          new DateTime(2022, 8, 1), 8.7, "9876543210", true  },
                    { 2, "Priya",  "Patel",  "priya.patel@student.edu",   new DateTime(2001, 11, 22), "Electronics Engineering",  new DateTime(2021, 8, 1), 9.1, "9123456789", true  },
                    { 3, "Rahul",  "Mehta",  "rahul.mehta@student.edu",   new DateTime(2003, 6, 30), "Mechanical Engineering",    new DateTime(2023, 8, 1), 7.5, "9988776655", true  },
                    { 4, "Sneha",  "Iyer",   "sneha.iyer@student.edu",    new DateTime(2000, 3, 10), "Data Science",              new DateTime(2020, 8, 1), 8.2, "9001122334", false }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(name: "Students");
        }
    }
}
