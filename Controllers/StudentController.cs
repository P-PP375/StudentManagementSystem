using System;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using StudentManagementSystem.Models;
using OfficeOpenXml;

public class StudentController : Controller
{
    StudentContext db = new StudentContext();

    public StudentController()
    {
        ExcelPackage.License.SetNonCommercialOrganization("StudentManagementSystem");
    }

public ActionResult Index(string search, string course)
        {
            var students = db.Students.AsQueryable();

            if (!string.IsNullOrEmpty(search))
                students = students.Where(s => s.Name.Contains(search));

            if (!string.IsNullOrEmpty(course))
                students = students.Where(s => s.Course == course);

            ViewBag.CourseList = db.Students
                         .Select(s => s.Course)
                         .Distinct()
                         .ToList();


            return View(students.ToList());
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        public ActionResult Edit(int id)
        {
            return View(db.Students.Find(id));
        }
        [HttpPost]
        public ActionResult Edit(Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(student);
        }
        public ActionResult Delete(int id)
        {
            var s = db.Students.Find(id);
            if (s != null)
            {
                db.Students.Remove(s);
                db.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        public ActionResult ExportExcel()
        {
            var students = db.Students.ToList();

            using (var p = new OfficeOpenXml.ExcelPackage())
            {
                var ws = p.Workbook.Worksheets.Add("Students");

                ws.Cells[1, 1].Value = "Name";
                ws.Cells[1, 2].Value = "Email";
                ws.Cells[1, 3].Value = "DOB";
                ws.Cells[1, 4].Value = "Course";
                ws.Cells[1, 5].Value = "Mobile";

                int r = 2;
                foreach (var s in students)
                {
                    ws.Cells[r, 1].Value = s.Name;
                    ws.Cells[r, 2].Value = s.Email;
                    ws.Cells[r, 3].Value = s.DateOfBirth.ToShortDateString();
                    ws.Cells[r, 4].Value = s.Course;
                    ws.Cells[r, 5].Value = s.MobileNumber;
                    r++;
                }

                return File(p.GetAsByteArray(),
                    "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                    "Students.xlsx");
            }
        }

        [HttpPost]
        public ActionResult ImportExcel(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength == 0)
                return RedirectToAction("Index");

            using (var p = new OfficeOpenXml.ExcelPackage(file.InputStream))
            {
                var ws = p.Workbook.Worksheets[1];

                for (int i = 2; i <= ws.Dimension.Rows; i++)
                {
                    Student s = new Student
                    {
                        Name = ws.Cells[i, 1].Text,
                        Email = ws.Cells[i, 2].Text,
                        DateOfBirth = DateTime.Parse(ws.Cells[i, 3].Text),
                        Course = ws.Cells[i, 4].Text,
                        MobileNumber = ws.Cells[i, 5].Text
                    };
                    db.Students.Add(s);
                }
                db.SaveChanges();
            }
            return RedirectToAction("Index");

        }
  }
