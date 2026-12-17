using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public class CourseDAO
    {
        // REPERE E09 - LISTE - Lit les courses dans l’ordre de leur date puis de leur code.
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
                            course.DateCourse = lecteur.GetDateTime(2);
                            course.Hippodrome = lecteur.GetString(3);

                            // Ces trois champs peuvent etre vides dans la base.
                            if (lecteur.IsDBNull(4) == false)
                            {
                                course.MaximumChevaux = lecteur.GetInt16(4);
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

        public static Course Rechercher(int id)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"SELECT id_course, libelle_course, date_course, hippodrome,
                        nb_max_chevaux, age_max_course, sexe_course, allocation_1, allocation_2,
                        allocation_3, allocation_4, allocation_5, arrivee_definitive
                        FROM dbo.course WHERE id_course = @id";
                    commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                    {
                        if (!lecteur.Read())
                            return null;
                        return new Course(lecteur.GetInt32(0), lecteur.GetString(1), lecteur.GetDateTime(2),
                            lecteur.GetString(3), lecteur.IsDBNull(4) ? (int?)null : lecteur.GetInt16(4),
                            lecteur.IsDBNull(5) ? (int?)null : lecteur.GetInt16(5),
                            lecteur.IsDBNull(6) ? null : lecteur.GetString(6),
                            lecteur.GetDecimal(7), lecteur.GetDecimal(8), lecteur.GetDecimal(9),
                            lecteur.GetDecimal(10), lecteur.GetDecimal(11), lecteur.GetBoolean(12));
                    }
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }

        // REPERE C04 - COMMUN - Transmet les limites absentes en NULL et les montants en décimal.
        private static void Parametrer(SqlCommand commande, Course course)
        {
            commande.Parameters.Add("@libelle", SqlDbType.NVarChar, 100).Value = course.Libelle;
            commande.Parameters.Add("@date", SqlDbType.Date).Value = course.DateCourse;
            commande.Parameters.Add("@hippodrome", SqlDbType.NVarChar, 100).Value = course.Hippodrome;
            commande.Parameters.Add("@maximum", SqlDbType.SmallInt).Value = (object)course.MaximumChevaux ?? DBNull.Value;
            commande.Parameters.Add("@age", SqlDbType.SmallInt).Value = (object)course.AgeMax ?? DBNull.Value;
            commande.Parameters.Add("@sexe", SqlDbType.NVarChar, 20).Value = (object)course.Sexe ?? DBNull.Value;
            decimal[] montants = { course.Allocation1, course.Allocation2, course.Allocation3,
                course.Allocation4, course.Allocation5 };
            for (int i = 0; i < montants.Length; i++)
            {
                SqlParameter montant = commande.Parameters.Add("@a" + (i + 1), SqlDbType.Decimal);
                montant.Precision = 12;
                montant.Scale = 2;
                montant.Value = montants[i];
            }
        }

        // REPERE X09 - AJOUT - OUTPUT INSERTED renvoie le code généré par SQL Server.
        public static int Ajouter(Course course)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"INSERT INTO dbo.course
                        (libelle_course, date_course, hippodrome, nb_max_chevaux, age_max_course,
                         sexe_course, allocation_1, allocation_2, allocation_3, allocation_4, allocation_5)
                        OUTPUT INSERTED.id_course
                        VALUES (@libelle, @date, @hippodrome, @maximum, @age, @sexe, @a1, @a2, @a3, @a4, @a5)";
                    Parametrer(commande, course);
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                    {
                        if (!lecteur.Read())
                            throw new InvalidOperationException("Code de course non retourné.");
                        return lecteur.GetInt32(0);
                    }
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }

        // REPERE A99 - MODIFICATION - Le filtre SQL protège les résultats et les engagements existants.
        public static int Modifier(Course course)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    // Vérifier les engagements au moment de l’écriture, sans toucher aux résultats.
                    commande.CommandText = @"UPDATE dbo.course SET libelle_course = @libelle,
                        date_course = @date, hippodrome = @hippodrome, nb_max_chevaux = @maximum,
                        age_max_course = @age, sexe_course = @sexe, allocation_1 = @a1, allocation_2 = @a2,
                        allocation_3 = @a3, allocation_4 = @a4, allocation_5 = @a5
                        WHERE id_course = @id AND arrivee_definitive = 0
                        AND (@maximum IS NULL OR @maximum >=
                            (SELECT COUNT(*) FROM dbo.engagement WHERE id_course = @id))
                        AND NOT EXISTS (
                            SELECT 1 FROM dbo.engagement e JOIN dbo.cheval c ON c.id_cheval = e.id_cheval
                            WHERE e.id_course = @id AND (
                                c.date_nais_cheval > @date
                                OR (@age IS NOT NULL AND DATEADD(year, @age + 1, c.date_nais_cheval) <= @date)
                                OR (@sexe IS NOT NULL AND @sexe <> N'les deux' AND LOWER(c.sexe_cheval) <> @sexe)
                            ))";
                    Parametrer(commande, course);
                    commande.Parameters.Add("@id", SqlDbType.Int).Value = course.Id;
                    return commande.ExecuteNonQuery();
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }
    }
}
