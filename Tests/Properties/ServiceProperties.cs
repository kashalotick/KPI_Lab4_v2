using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Online_Course_Enrollment_System_Properties.Domain;
using Online_Course_Enrollment_System_Properties.Tests.Arbitraries;

namespace Online_Course_Enrollment_System_Properties.Tests.Properties
{
    public class ServiceProperties
    {
        // Тест винятку без шаблону
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public static void Create_existing_course_throws(Course course)
        {
            var service = CreateService();
            service.CreateCourse(course.Id, course.Capacity);

            Action act = () => service.CreateCourse(course.Id, course.Capacity);

            act.Should().ThrowExactly<InvalidOperationException>();
        }


        // P5. Оракул
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public void P5_Oracle_service_enroll_equals_course_enroll(Course course, Student[] students, Student extra)
        {
            foreach (var s in students)
                course.Enroll(s);

            var direct = Copy(course);

            var service = CreateService();
            service.CreateCourse(course.Id, course.Capacity);
            foreach (var s in course.Students)
                service.Enroll(course.Id, s);

            var viaService = service.Enroll(course.Id, extra);
            var viaDirect = direct.Enroll(extra);

            viaService.Should().Be(viaDirect);
        }

        // Тест винятку без шаблону
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public Property Repository_get_missing_course_throws(Course saved, Course other)
        {
            var repo = new EnrollmentRepository();
            repo.Save(saved);

            bool applicable = other.Id != saved.Id;
            bool ok = true;

            if (applicable)
            {
                Action act = () => repo.Get(other.Id);
                act.Should().ThrowExactly<KeyNotFoundException>();
            }

            return ok.When(applicable);
        }

        // P7. Легко перевірити
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public void P7_EasyToVerify_TotalEnrollments_equals_successful_enrolls(Course[] courses, Student[] students)
        {
            var service = CreateService();
            int successes = 0;

            for (int i = 0; i < courses.Length; i++)
            {
                var id = $"C{i}";
                service.CreateCourse(id, courses[i].Capacity);

                foreach (var s in students)
                    if (service.Enroll(id, s))
                        successes++;
            }

            service.TotalEnrollments().Should().Be(successes);
        }

        // P7. Легко перевірити
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public void P7_EasyToVerify_CoursesOf_equals_successful_enrolls_of_student(Course[] courses, Student[] others,
            Student target)
        {
            var service = CreateService();
            var strangers = others.Where(s => s.Id != target.Id).ToArray();
            int successes = 0;

            for (int i = 0; i < courses.Length; i++)
            {
                var id = $"C{i}";
                service.CreateCourse(id, courses[i].Capacity);

                foreach (var s in strangers) 
                    service.Enroll(id, s);

                if (service.Enroll(id, target))
                    successes++;
            }

            service.CoursesOf(target.Id).Should().Be(successes);
        }

        private static Course Copy(Course c)
        {
            var copy = new Course(c.Id, c.Capacity);
            foreach (var s in c.Students)
                copy.Enroll(s);
            return copy;
        }

        private static EnrollmentService CreateService()
        {
            var repo = new EnrollmentRepository();
            var service = new EnrollmentService(repo);
            return service;
        }
    }
}