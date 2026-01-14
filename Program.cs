using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

//Enterprise Training Management System (ETMS)
//A platform used by an L&D organization to manage learners, trainers, courses, enrollments, and session analytics.


namespace Day6_demo_2
{
    // Basic Course class
    public class Course
    {
        public string Code { get; set; }
        public string Title { get; set; }
        public string Trainer { get; set; }
    }
    // Enrollment Request class
    public class EnrollmentRequest
    {
        public int LearnerId { get; set; }
        public string CourseCode { get; set; }
    }
    // Admin Action class (for undo functionality)
    public class AdminAction
    {
        public string ActionDescription { get; set; }
    }
    // Session class
    public class Session
    {
        public DateTime StartTime { get; set; }
        public string Topic { get; set; }
    }
    public class ETMSPlatform
    {
        // Collections
        private List<Course> courseCatalog = new List<Course>();
        private Dictionary<string, Course> courseLookup = new Dictionary<string, Course>();
        private HashSet<int> enrolledLearners = new HashSet<int>();
        private Queue<EnrollmentRequest> enrollmentQueue = new Queue<EnrollmentRequest>();
        private Stack<AdminAction> adminActions = new Stack<AdminAction>();
        private SortedList<DateTime, Session> sessions = new SortedList<DateTime, Session>();
        private ConcurrentDictionary<int, string> concurrentEnrollments = new ConcurrentDictionary<int, string>();

        // Manage Course Catalog
        public void AddCourse(Course course)
        {
            courseCatalog.Add(course);
            courseLookup[course.Code] = course;
            Console.WriteLine($"Course added: {course.Title}");
        }
        // Fast Course Lookup
        public Course GetCourseByCode(string code)
        {
            return courseLookup.ContainsKey(code) ? courseLookup[code] : null;
        }
        // Avoid Duplicate Enrollment
        public bool EnrollLearner(int learnerId, string courseCode)
        {
            if (enrolledLearners.Contains(learnerId))
            {
                Console.WriteLine("Duplicate enrollment prevented.");
                return false;
            }
            enrolledLearners.Add(learnerId);
            enrollmentQueue.Enqueue(new EnrollmentRequest { LearnerId = learnerId, CourseCode = courseCode });
            Console.WriteLine($"Learner {learnerId} enrolled in {courseCode}");
            return true;
        }
        // Process Enrollment Requests
        public void ProcessEnrollments()
        {
            while (enrollmentQueue.Count > 0)
            {
                var request = enrollmentQueue.Dequeue();
                Console.WriteLine($"Processing enrollment: Learner {request.LearnerId} -> Course {request.CourseCode}");
            }
        }
        // Undo Admin Action
        public void PerformAdminAction(string description)
        {
            adminActions.Push(new AdminAction { ActionDescription = description });
            Console.WriteLine($"Admin action performed: {description}");
        }
        public void UndoLastAdminAction()
        {
            if (adminActions.Count > 0)
            {
                var action = adminActions.Pop();
                Console.WriteLine($"Undoing admin action: {action.ActionDescription}");
            }
            else
            {
                Console.WriteLine("No admin actions to undo.");
            }
        }
        // Display Sessions Sorted
        public void AddSession(Session session)
        {
            sessions[session.StartTime] = session;
        }

        public void DisplaySessions()
        {
            foreach (var kvp in sessions)
            {
                Console.WriteLine($"{kvp.Key}: {kvp.Value.Topic}");
            }
        }
        // Handle Concurrent Enrollments
        public void ConcurrentEnroll(int learnerId, string courseCode)
        {
            if (concurrentEnrollments.TryAdd(learnerId, courseCode))
            {
                Console.WriteLine($"Concurrent enrollment success: Learner {learnerId} -> {courseCode}");
            }
            else
            {
                Console.WriteLine($"Concurrent enrollment failed: Learner {learnerId} already enrolled.");
            }
        }
        class Program
        {
            static void Main()
            {
                ETMSPlatform etms = new ETMSPlatform();

                // Add courses
                etms.AddCourse(new Course { Code = "C101", Title = "C# Basics", Trainer = "Alice" });
                etms.AddCourse(new Course { Code = "C102", Title = "Advanced C#", Trainer = "Bob" });

                // Lookup
                var course = etms.GetCourseByCode("C101");
                Console.WriteLine($"Lookup result: {course?.Title}");

                // Enroll learners
                etms.EnrollLearner(1, "C101");
                etms.EnrollLearner(1, "C101"); // duplicate prevented
                etms.ProcessEnrollments();
                //Admin actions
                etms.PerformAdminAction("Added new course");
                etms.PerformAdminAction("Deleted old course");
                etms.UndoLastAdminAction();

                // Sessions
                etms.AddSession(new Session { StartTime = DateTime.Now.AddHours(1), Topic = "Intro to C#" });
                etms.AddSession(new Session { StartTime = DateTime.Now.AddHours(2), Topic = "Generics in C#" });
                etms.DisplaySessions();

                // Concurrent enrollments
                etms.ConcurrentEnroll(2, "C102");
                etms.ConcurrentEnroll(2, "C103"); // fails because learner already enrolled
            }
        }

    }

















}
