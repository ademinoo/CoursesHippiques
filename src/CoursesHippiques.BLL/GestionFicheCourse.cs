using System.Collections.Generic;
using CoursesHippiques.BO;
using CoursesHippiques.DAL;

namespace CoursesHippiques.BLL
{
    public class GestionFicheCourse
    {
        public static List<Course> ListerCourses()
        {
            // Une session est obligatoire. Le consultant peut aussi lire la liste.
            GestionUtilisateurs.ExigerAcces(false);
            List<Course> courses = CourseDAO.Lister();
            return courses;
        }
    }
}
