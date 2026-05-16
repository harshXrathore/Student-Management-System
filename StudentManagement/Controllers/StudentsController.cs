using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StudentManagement.Data;
using StudentManagement.Models;

namespace StudentManagement.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public StudentsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Students
        public async Task<IActionResult> Index(string searchString, string courseFilter, string statusFilter, string sortOrder)
        {
            ViewData["NameSortParam"]       = string.IsNullOrEmpty(sortOrder) ? "name_desc" : "";
            ViewData["GpaSortParam"]        = sortOrder == "gpa" ? "gpa_desc" : "gpa";
            ViewData["EnrollSortParam"]     = sortOrder == "enroll" ? "enroll_desc" : "enroll";
            ViewData["CurrentSearch"]       = searchString;
            ViewData["CurrentCourse"]       = courseFilter;
            ViewData["CurrentStatus"]       = statusFilter;
            ViewData["CurrentSort"]         = sortOrder;

            var students = _context.Students.AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                students = students.Where(s =>
                    s.FirstName.Contains(searchString) ||
                    s.LastName.Contains(searchString) ||
                    s.Email.Contains(searchString));
            }

            // Filter by course
            if (!string.IsNullOrEmpty(courseFilter))
                students = students.Where(s => s.Course == courseFilter);

            // Filter by status
            if (statusFilter == "active")
                students = students.Where(s => s.IsActive);
            else if (statusFilter == "inactive")
                students = students.Where(s => !s.IsActive);

            // Sorting
            students = sortOrder switch
            {
                "name_desc"    => students.OrderByDescending(s => s.LastName),
                "gpa"          => students.OrderBy(s => s.GPA),
                "gpa_desc"     => students.OrderByDescending(s => s.GPA),
                "enroll"       => students.OrderBy(s => s.EnrollmentDate),
                "enroll_desc"  => students.OrderByDescending(s => s.EnrollmentDate),
                _              => students.OrderBy(s => s.LastName)
            };

            // Populate course dropdown
            ViewData["Courses"] = await _context.Students.Select(s => s.Course).Distinct().ToListAsync();

            // Summary stats
            var allStudents = await _context.Students.ToListAsync();
            ViewData["TotalStudents"]  = allStudents.Count;
            ViewData["ActiveStudents"] = allStudents.Count(s => s.IsActive);
            ViewData["AvgGPA"]         = allStudents.Any() ? allStudents.Average(s => s.GPA).ToString("F2") : "0.00";

            return View(await students.ToListAsync());
        }

        // GET: Students/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // GET: Students/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("FirstName,LastName,Email,DateOfBirth,Course,EnrollmentDate,GPA,PhoneNumber,IsActive")] Student student)
        {
            if (ModelState.IsValid)
            {
                // Check for duplicate email
                if (await _context.Students.AnyAsync(s => s.Email == student.Email))
                {
                    ModelState.AddModelError("Email", "A student with this email already exists.");
                    return View(student);
                }

                _context.Add(student);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Student {student.FullName} added successfully!";
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,FirstName,LastName,Email,DateOfBirth,Course,EnrollmentDate,GPA,PhoneNumber,IsActive")] Student student)
        {
            if (id != student.Id) return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    // Check duplicate email (exclude self)
                    if (await _context.Students.AnyAsync(s => s.Email == student.Email && s.Id != student.Id))
                    {
                        ModelState.AddModelError("Email", "Another student with this email already exists.");
                        return View(student);
                    }

                    _context.Update(student);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = $"Student {student.FullName} updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!StudentExists(student.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            return View(student);
        }

        // GET: Students/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var student = await _context.Students.FirstOrDefaultAsync(m => m.Id == id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student != null)
            {
                string name = student.FullName;
                _context.Students.Remove(student);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Student {name} deleted successfully!";
            }
            return RedirectToAction(nameof(Index));
        }

        // POST: Toggle active status
        [HttpPost]
        public async Task<IActionResult> ToggleStatus(int id)
        {
            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            student.IsActive = !student.IsActive;
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"{student.FullName} marked as {(student.IsActive ? "Active" : "Inactive")}.";
            return RedirectToAction(nameof(Index));
        }

        private bool StudentExists(int id) => _context.Students.Any(e => e.Id == id);
    }
}
