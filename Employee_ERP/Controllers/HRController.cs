using Employee_ERP.Models;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using MailKit.Net.Smtp;
using System;
using System.Linq;

namespace Employee_ERP.Controllers
{
    public class HRController : Controller
    {
        private readonly EmployContext emp;

        public HRController(EmployContext emp)
        {
            this.emp = emp;
        }

        // -------------------------------- DASHBOARD ---------------------------------
        public IActionResult Dashboard()
        {
            return View();
        }

        // -------------------------------- EMPLOYEES ---------------------------------
        public IActionResult Employees()
        {
            return View(emp.Employees.ToList());
        }

        [HttpGet]
        public IActionResult CreateEmployee()
        {
            return View();
        }

        [HttpPost]
        public IActionResult CreateEmployee(Employee empModel)
        {
            // 1️⃣ DUPLICATE CHECK
            var exists = emp.Employees.Any(e =>
                e.Email == empModel.Email ||
                e.Phone == empModel.Phone
            );

            if (exists)
            {
                TempData["Error"] = "❗ Employee already exists with same Email or Phone.";
                return View(empModel);
            }

            // 2️⃣ GENERATE EMPLOYEE ID (VERY IMPORTANT)
            empModel.EmpId = GenerateEmployeeId();

            // 3️⃣ GENERATE PASSWORD
            empModel.Password = GeneratePassword();

            // 4️⃣ SAVE EMPLOYEE
            emp.Employees.Add(empModel);
            emp.SaveChanges();

            // 5️⃣ SEND EMAIL
            string subject = "Welcome to the Company - Your Employee Login Details";

            string message = $@"
                <h3>Welcome, {empModel.FullName}!</h3>
                <p>Your employee account has been created.</p>
                <p><b>Employee ID:</b> {empModel.EmpId}</p>
                <p><b>Password:</b> {empModel.Password}</p>
                <br/>
                <p>You can now log in using the Employee Portal.</p>
            ";

            SendEmail(empModel.Email, subject, message);

            TempData["Success"] = "Employee created successfully & login details emailed!";
            return RedirectToAction("Employees");
        }

        // 📌 Employee ID Generator (EM + 4-digit random)
        private string GenerateEmployeeId()
        {
            return "EM" + new Random().Next(1000, 9999);
        }

        // 📌 Password Generator
        private string GeneratePassword()
        {
            var chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";
            var random = new Random();
            return new string(Enumerable
                .Repeat(chars, 8)
                .Select(s => s[random.Next(s.Length)])
                .ToArray());
        }

        // 📌 Email Sender
        private void SendEmail(string toEmail, string subject, string message)
        {
            var email = new MimeMessage();
            email.From.Add(new MailboxAddress("HR Department", "marhadsh109@gmail.com"));
            email.To.Add(new MailboxAddress("", toEmail));
            email.Subject = subject;

            var builder = new BodyBuilder { HtmlBody = message };
            email.Body = builder.ToMessageBody();

            using (var smtp = new SmtpClient())
            {
                smtp.Connect("smtp.gmail.com", 587, SecureSocketOptions.StartTls);

                smtp.Authenticate("marhadsh109@gmail.com", "jncrathurtwwefuc");

                smtp.Send(email);
                smtp.Disconnect(true);
            }
        }

        //-------------------------------- JOBS --------------------------------

        [HttpGet]
        public IActionResult AddJob()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddJob(Job job)
        {
            if (!ModelState.IsValid)
            {
                return View(job);
            }

            emp.Jobs.Add(job);
            emp.SaveChanges();

            TempData["Success"] = "Job added successfully!";
            return RedirectToAction("AddJob");
        }


        // ------------------------------- OTHERS (OPTIONAL PAGES) -------------------------------
        public IActionResult LeaveRequests()
        {
            return View();
        }

        public IActionResult Applicants()
        {
            return View(emp.Users.ToList());
        }

        public IActionResult ExamResults()
        {
            return View(emp.Users.ToList());
        }

      

        public IActionResult Interviews()
        {
            return View();
        }

        public IActionResult Attendance()
        {
            return View();
        }
    }
}
