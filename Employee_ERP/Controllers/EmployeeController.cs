using Employee_ERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Employee_ERP.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployContext emp;

        public EmployeeController(EmployContext emp)
        {
            this.emp = emp;
        }

        // ------------------ LOGIN (GET) ------------------
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        // ------------------ LOGIN (POST) ------------------
        [HttpPost]
        public IActionResult Login(string empId, string password)
        {
            var empData = emp.Employees
                .FirstOrDefault(e => e.EmpId == empId && e.Password == password);

            if (empData == null)
            {
                ViewBag.Error = "Invalid Employee ID or Password!";
                return View();
            }

            // ---- SAVE SESSION VALUES ----
            HttpContext.Session.SetString("EmpId", empData.EmpId);
            HttpContext.Session.SetString("EmpName", empData.FullName);

            return RedirectToAction("Dashboard", new { id = empData.EmpId });
        }


        // ------------------ DASHBOARD ------------------
        public IActionResult Dashboard(string id)
        {
            // CHECK SESSION
            var sessionId = HttpContext.Session.GetString("EmpId");

            if (string.IsNullOrEmpty(sessionId) || sessionId != id)
                return RedirectToAction("Login");

            var employee = emp.Employees.Find(id);

            if (employee == null)
                return RedirectToAction("Login");

            ViewBag.EmpName = employee.FullName;

            return View(employee);
        }


        // ------------------ PROFILE (GET) ------------------
        [HttpGet]
        public IActionResult Profile(string id)
        {
            // AUTH CHECK
            var sessionId = HttpContext.Session.GetString("EmpId");
            if (sessionId == null || sessionId != id)
                return RedirectToAction("Login");

            var employee = emp.Employees.Find(id);

            if (employee == null)
                return RedirectToAction("Dashboard", new { id = sessionId });

            return View(employee);
        }

        // ------------------ PROFILE (POST) ------------------
        [HttpPost]
        public IActionResult Profile(Employee model)
        {
            var empData = emp.Employees.Find(model.EmpId);

            if (empData != null)
            {
                empData.FullName = model.FullName;
                empData.Email = model.Email;
                empData.Education = model.Education;
                empData.Skills = model.Skills;
                empData.Phone = model.Phone;

                emp.Employees.Update(empData);
                emp.SaveChanges();
            }

            ViewBag.Message = "Profile updated successfully!";
            return View(model);
        }


        // ------------------ APPLY LEAVE (GET) ------------------
        [HttpGet]
        public IActionResult ApplyLeave(string id)
        {
            var sessionId = HttpContext.Session.GetString("EmpId");

            if (sessionId == null || sessionId != id)
                return RedirectToAction("Login");

            var empData = emp.Employees.Find(id);

            ViewBag.EmpId = id;
            ViewBag.EmpName = empData?.FullName;

            return View();
        }
    }
}
