using System.Collections.Generic;
using System.Data.SqlClient;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public class CourseDAO
    {
        public static List<Course> Lister()
        {
            List<Course> courses = new List<Course>();
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = new SqlCommand())
                {
                    commande.Connection = connexion;
                    // Lit les courses par date, puis par code pour garder un ordre stable.
                    commande.CommandText = @"SELECT id_course, libelle_course, date_course,
                        hippodrome, nb_max_chevaux, age_max_course, sexe_course,
                        allocation_1, allocation_2, allocation_3, allocation_4,
                        allocation_5, arrivee_definitive
                        FROM dbo.course ORDER BY date_course, id_course";

                    using (SqlDataReader lecteur = commande.ExecuteReader())
                    {
                        // Chaque ligne SQL devient un objet Course.
                        while (lecteur.Read())
                        {
                            Course course = new Course();
                            course.Id = lecteur.GetInt32(0);
                            course.Libelle = lecteur.GetString(1);
                            course.Date = lecteur.GetDateTime(2);
                            course.Hippodrome = lecteur.GetString(3);

                            // Ces trois champs peuvent etre vides dans la base.
                            if (lecteur.IsDBNull(4) == false)
                            {
                                course.NbMaxChevaux = lecteur.GetInt16(4);
                            }
                            if (lecteur.IsDBNull(5) == false)
                            {
                                course.AgeMax = lecteur.GetInt16(5);
                            }
                            if (lecteur.IsDBNull(6) == false)
                            {
                                course.Sexe = lecteur.GetString(6);
                            }

                            course.Allocation1 = lecteur.GetDecimal(7);
                            course.Allocation2 = lecteur.GetDecimal(8);
                            course.Allocation3 = lecteur.GetDecimal(9);
                            course.Allocation4 = lecteur.GetDecimal(10);
                            course.Allocation5 = lecteur.GetDecimal(11);
                            course.ArriveeDefinitive = lecteur.GetBoolean(12);
                            courses.Add(course);
                        }
                    }
                }
            }
            finally
            {
                // Ferme la connexion meme si la lecture echoue.
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
            return courses;
        }
    }
}
