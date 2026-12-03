using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using CampusMvc.Models;
using CampusMvc.Services;
using CampusMvc.ViewModels;

namespace CampusMvc.Controllers
{
    public class StudentsController : Controller
    {
        private readonly IStudentStore _store;

        public StudentsController(IStudentStore store)
            => _store = store;

        public IActionResult Index()
            => View(_store.GetAll());

        public IActionResult Details(int id)
        {
            var student = _store.Find(id);
            if (student is null) return NotFound();
            return View(student);
        }

        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(StudentCreateVm input)
        {
            if (!ModelState.IsValid) return View(input);

            _store.Add(new Student
            {
                FullName = input.FullName,
                Email = input.Email,
                Course = input.Course,
                Block = input.Block
            });
            return RedirectToAction(nameof(Index));
        }

    }
}