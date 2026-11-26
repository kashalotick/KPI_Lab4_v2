using FluentAssertions;
using FsCheck;
using FsCheck.Fluent;
using FsCheck.Xunit;
using Online_Course_Enrollment_System_Properties.Domain;
using Online_Course_Enrollment_System_Properties.Tests.Arbitraries;

namespace Online_Course_Enrollment_System_Properties.Tests.Properties
{
    public class CourseProperties
    {
        // P2. Інваріант
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public static void P2_Invariant_free_sets_and_student_count(Course course, Student[] students)
        {
            FillCourse(course, students);

            course.FreeSeats.Should().BeInRange(0, course.Capacity);
            course.Students.Count.Should().BeInRange(0, course.Capacity);
        }

        // без шаблону
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public static Property Enroll_rejected_when_course_full(Course course, Student[] students, Student extra)
        {
            FillCourse(course, students);

            bool applicable = course.IsFull && !course.IsEnrolled(extra.Id);
            bool ok = true;

            if (applicable)
            {
                var before = course.Students.Count;
                var result = course.Enroll(extra);

                ok = !result && course.Students.Count == before;
            }

            return ok.When(applicable);
        }


        // P3. Ідемпотентність
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public static Property Enroll_the_same_student(Course course, Student student)
        {
            bool first = course.Enroll(student);
            bool applicable = first;
            bool ok = true;

            if (applicable)
            {
                int before = course.Students.Count;
                var second = course.Enroll(student);
                ok = !second && course.Students.Count == before;
            }

            return ok.When(applicable);
        }


        // P8. Без винятків
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public static void P8_NoException_enroll_never_throws_for_valid_students(Course course, Student[] students)
        {
            Action act = () => FillCourse(course, students);
            act.Should().NotThrow();
        }
        
        // Тест винятку без шаблону
        [Property(Arbitrary = new[] { typeof(CourseArbitraries) })]
        public Property Unenroll_not_enrolled_student_throws(Course course, Student[] students, Student other)
        {
            FillCourse(course, students);

            bool applicable = !course.IsEnrolled(other.Id);
            bool ok = true;

            if (applicable)
            {
                Action act = () => course.Unenroll(other.Id);
                act.Should().ThrowExactly<InvalidOperationException>();
            }

            return ok.When(applicable);
        }

        private static void FillCourse(Course course, Student[] students)
        {
            foreach (var s in students)
                course.Enroll(s);
        }
    }
}