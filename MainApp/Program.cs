using Domain.Models;
using Infrastructure.Service;
using Infrastructure.Interfaces;
using System.Data;

var studentService = new StudentService();
var courseService = new CourseService();
var enrollmentService = new EnrollmentService();

while (true)
{
    Console.WriteLine("\n=== Course Management ===");
    Console.WriteLine("1. Students");
    Console.WriteLine("2. Courses");
    Console.WriteLine("3. Enrollments");
    Console.WriteLine("4. Analytics");
    Console.WriteLine("0. Exit");
    Console.Write("Select: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1": StudentMenu(); break;
        case "2": CourseMenu(); break;
        case "3": EnrollmentMenu(); break;
        case "4": AnalyticsMenu(); break;
        case "0": return;
        default: Console.WriteLine("Invalid choice"); break;
    }
}

// -------------------- Menus ----------------------

void StudentMenu()
{
    Console.WriteLine("\n--- Students ---");
    Console.WriteLine("1. Add Student");
    Console.WriteLine("2. List Students");
    Console.WriteLine("3. Update Student");
    Console.WriteLine("4. Delete Student");
    Console.Write("Choice: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Full Name: ");
            var name = Console.ReadLine()!;
            Console.Write("Email: ");
            var email = Console.ReadLine()!;
            Console.Write("Birth Date (yyyy-mm-dd): ");
            var birth = DateTime.Parse(Console.ReadLine()!);

            studentService.AddStudent(new Student { FullName = name, Email = email, BirthDate = birth });
            Console.WriteLine("Student added.");
            break;

        case "2":
            var students = studentService.GetAllStudents();
            Console.WriteLine("ID | Full Name | Email | BirthDate");
            foreach (var s in students)
                Console.WriteLine($"{s.Id} | {s.FullName} | {s.Email} | {s.BirthDate:yyyy-MM-dd}");
            break;

        case "3":
            Console.Write("Student ID to update: ");
            var sid = Convert.ToInt32(Console.ReadLine());
            var student = studentService.GetStudentById(sid);
            if (student == null) { Console.WriteLine("Not found"); break; }

            Console.Write("New Full Name: ");
            student.FullName = Console.ReadLine()!;
            Console.Write("New Email: ");
            student.Email = Console.ReadLine()!;
            Console.Write("New Birth Date (yyyy-mm-dd): ");
            student.BirthDate = DateTime.Parse(Console.ReadLine()!);
            studentService.UpdateStudent(student);
            Console.WriteLine("Student updated.");
            break;

        case "4":
            Console.Write("Student ID to delete: ");
            var did = Convert.ToInt32(Console.ReadLine());
            studentService.DeleteStudent(did);
            Console.WriteLine("Student deleted.");
            break;

        default: Console.WriteLine("Invalid"); break;
    }
}

void CourseMenu()
{
    Console.WriteLine("\n--- Courses ---");
    Console.WriteLine("1. Add Course");
    Console.WriteLine("2. List Courses");
    Console.WriteLine("3. Update Course");
    Console.WriteLine("4. Delete Course");
    Console.Write("Choice: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Title: ");
            var title = Console.ReadLine()!;
            Console.Write("Price: ");
            var price = Convert.ToDecimal(Console.ReadLine());
            Console.Write("Duration Weeks: ");
            var dur = Convert.ToInt32(Console.ReadLine());
            courseService.AddCourse(new Course { Title = title, Price = price, DurationWeeks = dur });
            Console.WriteLine("Course added.");
            break;

        case "2":
            var courses = courseService.GetAllCourses();
            Console.WriteLine("ID | Title | Price | Duration");
            foreach (var c in courses)
                Console.WriteLine($"{c.Id} | {c.Title} | {c.Price} | {c.DurationWeeks}");
            break;

        case "3":
            Console.Write("Course ID to update: ");
            var cid = Convert.ToInt32(Console.ReadLine());
            var course = courseService.GetCourseById(cid);
            if (course == null) { Console.WriteLine("Not found"); break; }

            Console.Write("New Title: ");
            course.Title = Console.ReadLine()!;
            Console.Write("New Price: ");
            course.Price = Convert.ToDecimal(Console.ReadLine());
            Console.Write("New Duration Weeks: ");
            course.DurationWeeks = Convert.ToInt32(Console.ReadLine());
            courseService.UpdateCourse(course);
            Console.WriteLine("Course updated.");
            break;

        case "4":
            Console.Write("Course ID to delete: ");
            var dcid = Convert.ToInt32(Console.ReadLine());
            courseService.DeleteCourse(dcid);
            Console.WriteLine("Course deleted.");
            break;

        default: Console.WriteLine("Invalid"); break;
    }
}

void EnrollmentMenu()
{
    Console.WriteLine("\n--- Enrollments ---");
    Console.WriteLine("1. Enroll Student");
    Console.WriteLine("2. List Enrollments");
    Console.WriteLine("3. Delete Enrollment");
    Console.Write("Choice: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            Console.Write("Student ID: ");
            var sid = Convert.ToInt32(Console.ReadLine());
            Console.Write("Course ID: ");
            var cid = Convert.ToInt32(Console.ReadLine());
            Console.Write("IspaId : 'True'or 'False': ");
            var ispaid = Convert.ToBoolean(Console.ReadLine());
            enrollmentService.EnrollStudent(sid, cid, ispaid);
            Console.WriteLine("Enrollment added.");
            break;

        case "2":
            var enrolls = enrollmentService.GetAllEnrollments();
            Console.WriteLine("ID | StudentID | CourseID | EnrolledAt | Paid");
            foreach (var e in enrolls)
                Console.WriteLine($"{e.Id} | {e.StudentId} | {e.CourseId} | {e.EnrolledAt:yyyy-MM-dd} | {e.IsPaid}");
            break;

        case "3":
            Console.Write("Enrollment ID to delete: ");
            var eid = Convert.ToInt32(Console.ReadLine());
            enrollmentService.DeleteEnrollment(eid);
            Console.WriteLine("Enrollment deleted.");
            break;

        default: Console.WriteLine("Invalid"); break;
    }
}

void AnalyticsMenu()
{
    Console.WriteLine("\n--- Analytics ---");
    Console.WriteLine("1. Most Expensive Course");
    Console.WriteLine("2. Student Count per Course");
    Console.WriteLine("3. Average Price of Enrolled Courses");
    Console.WriteLine("4. Students Without Courses");
    Console.Write("Choice: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            var dt = enrollmentService.GetMostExpensiveCourse();
            foreach (DataRow row in dt.Rows)
                Console.WriteLine($"{row["id"]} | {row["title"]} | {row["price"]}");
            break;

        case "2":
            var dt2 = enrollmentService.GetStudentCountPerCourse();
            foreach (DataRow row in dt2.Rows)
                Console.WriteLine($"{row["title"]} | {row["count"]}");
            break;

        case "3":
            var dt3 = enrollmentService.GetAveragePriceOfEnrolledCourses();
            if (dt3.Rows.Count > 0)
                Console.WriteLine($"Average Price: {dt3.Rows[0]["avg"]}");
            break;

        case "4":
            var dt4 = enrollmentService.GetStudentsWithoutCourses();
            foreach (DataRow row in dt4.Rows)
                Console.WriteLine($"{row["id"]} | {row["full_name"]} | {row["email"]}");
            break;

        default: Console.WriteLine("Invalid"); break;
    }
}