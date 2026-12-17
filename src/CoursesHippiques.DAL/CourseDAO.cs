using System;
using System.Data;
using System.Data.SqlClient;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public class CourseDAO
    {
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
