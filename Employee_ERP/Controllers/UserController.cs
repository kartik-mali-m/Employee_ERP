using Employee_ERP.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace Employee_ERP.Controllers
{
    public class UserController : Controller
    {
        private readonly EmployContext emp;

        public UserController(EmployContext emp)
        {
            this.emp = emp;
        }

        //// ================= REGISTER =================
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User u)
        {
            emp.Users.Add(u);
            emp.SaveChanges();
            TempData["msg"] = "Registration Successful";
            return RedirectToAction("Login");
        }

        // ================= LOGIN =================
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string t1, string t2)
        {
            var user = emp.Users
                .FirstOrDefault(u => u.Email == t1 && u.PasswordHash == t2);

            if (user == null)
            {
                ViewBag.Error = "Invalid Email or Password!";
                return View();
            }

            // SAVE SESSION
            HttpContext.Session.SetString("UserId", user.Id.ToString());
            HttpContext.Session.SetString("UserName", user.FullName);

            // REDIRECT TO DASHBOARD
            return RedirectToAction("UserIndex", new { id = user.Id });
        }

        // ================= USER DASHBOARD =================
        public IActionResult UserIndex()
        {
            var userIdStr = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userIdStr))
                return RedirectToAction("Login", "Auth");

            int userId = int.Parse(userIdStr);

            var user = emp.Users.Find(userId);

            // 🔹 Dashboard stats
            ViewBag.JobsApplied = emp.JobApplications
                .Count(a => a.UserId == userId);

            ViewBag.ProfileStatus = user.IsProfileCompleted ? "Completed" : "Pending";
            ViewBag.ExamStatus = "Pending"; // connect later
            ViewBag.Messages = 0;

            return View(user); // ✅ VERY IMPORTANT
        }



        public IActionResult UserProfile(int id)
        {
            var sessionId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(sessionId) || sessionId != id.ToString())
                return RedirectToAction("Login");
            var user = emp.Users.Find(id);
            if (user == null)
                return RedirectToAction("Login");
            return View(user); // Views/User/UserProfile.cshtml

        }
        public IActionResult Profile()
        {
            var userId = HttpContext.Session.GetString("UserId");
            if (string.IsNullOrEmpty(userId))
                return RedirectToAction("Login");

            var user = emp.Users.FirstOrDefault(u => u.Id == int.Parse(userId));
            if (user == null)
                return RedirectToAction("Login");

            return View(user);
        }


        public IActionResult Jobs()
        {
            var jobs = emp.Jobs.ToList();   // jobs added by HR
            return View(jobs);
        }

        [HttpGet]
        public IActionResult ApplyJob(int id)
        {
            var job = emp.Jobs.Find(id);
            if (job == null) return RedirectToAction("Jobs");

            return View(job);
        }


        [HttpPost]
        public IActionResult ApplyJob(int JobId, string Message)
        {
            int userId = int.Parse(HttpContext.Session.GetString("UserId"));

            bool alreadyApplied = emp.JobApplications
                .Any(a => a.JobId == JobId && a.UserId == userId);

            if (alreadyApplied)
            {
                TempData["Error"] = "Already applied";
                return RedirectToAction("Jobs");
            }

            var application = new JobApplication
            {
                JobId = JobId,
                UserId = userId,
                Message = Message
            };

            emp.JobApplications.Add(application);
            emp.SaveChanges();

            TempData["Success"] = "Applied successfully";
            return RedirectToAction("Jobs");
        }

        // ================= LOGOUT =================
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
