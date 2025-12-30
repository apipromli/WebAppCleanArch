using Microsoft.AspNetCore.Mvc;
using WebAppCleanArch.Application.Students;
using WebAppCleanArch.Web.ViewModels;

namespace WebAppCleanArch.Web.Controllers
{
    public class StudentController : Controller
    {
        private readonly StudentService _service;

        public StudentController(StudentService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index(string search)
        {
            var students = await _service.GetStudentsAsync(search);
            ViewBag.Search = search;
            return View(students);
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _service.GetStudentAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        public async Task<IActionResult> Create()
        {
            return View(new StudentCourseVM
            {
                AllCourses = await _service.GetCoursesAsync()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentCourseVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AllCourses = await _service.GetCoursesAsync();
                return View(vm);
            }

            await _service.CreateAsync(vm.Student, vm.SelectedCourseIds);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var student = await _service.GetStudentAsync(id);
            if (student == null) return NotFound();

            return View(new StudentCourseVM
            {
                Student = student,
                AllCourses = await _service.GetCoursesAsync(),
                SelectedCourseIds = student.StudentCourses.Select(sc => sc.CourseId).ToList()
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudentCourseVM vm)
        {
            if (!ModelState.IsValid)
            {
                vm.AllCourses = await _service.GetCoursesAsync();
                return View(vm);
            }

            await _service.UpdateAsync(vm.Student, vm.SelectedCourseIds);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Delete(int id)
        {
            var student = await _service.GetStudentAsync(id);
            if (student == null) return NotFound();
            return View(student);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.DeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}
