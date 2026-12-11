using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public class EntraineurDAO
    {
        // REPERE A25 - COMMUN - Liste utilisée dans l'accueil et dans le choix d'un entraîneur.
        public static List<Entraineur> Lister()
        {
            List<Entraineur> resultat = new List<Entraineur>();
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"SELECT id_entraineur,nom_entraineur,prenom_entraineur,
                    date_nais_entraineur,civilite_entraineur,localisation_entraineur
                    FROM dbo.entraineur ORDER BY nom_entraineur,prenom_entraineur,id_entraineur";
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                        while (lecteur.Read())
                            resultat.Add(new Entraineur(lecteur.GetInt32(0), lecteur.GetString(1),
                                lecteur.GetString(2), lecteur.GetDateTime(3), lecteur.GetString(4), lecteur.GetString(5)));
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
            return resultat;
        }

        // REPERE A26 - Exécute un comptage avec un identifiant paramétré.
        // Le texte SQL est choisi par les méthodes de cette classe, jamais par une saisie utilisateur.
        private static int Compter(string sql, int id)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = sql;
                    commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    // Lire la première ligne du résultat avec la méthode du cours.
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                    {
                        if (lecteur.Read())
                        {
                            return lecteur.GetInt32(0);
                        }
                    }
                    return 0;
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }

        // REPERE A27 - ADEM - Vérifie que l'entraîneur choisi existe avant de rattacher le cheval.
        public static bool Existe(int id)
        {
            return Compter("SELECT COUNT(*) FROM dbo.entraineur WHERE id_entraineur=@id", id) == 1;
        }
        // REPERE A28 - ADEM - Compte les chevaux liés à l'entraîneur avant sa suppression.
        public static int CompterChevaux(int id)
        {
            return Compter("SELECT COUNT(*) FROM dbo.cheval WHERE id_entraineur=@id", id);
        }

        // REPERE X01 - AXEL - Modification d'un entraîneur. Ce n'est pas la suppression réalisée par Adem.
        public static int Modifier(Entraineur entraineur)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"UPDATE dbo.entraineur SET nom_entraineur=@nom,
                    prenom_entraineur=@prenom,date_nais_entraineur=@date,
                    civilite_entraineur=@civilite,localisation_entraineur=@ville WHERE id_entraineur=@id";
                    commande.Parameters.Add("@id", SqlDbType.Int).Value = entraineur.Id;
                    commande.Parameters.Add("@nom", SqlDbType.NVarChar, 80).Value = entraineur.Nom;
                    commande.Parameters.Add("@prenom", SqlDbType.NVarChar, 80).Value = entraineur.Prenom;
                    commande.Parameters.Add("@date", SqlDbType.Date).Value = entraineur.DateNaissance;
                    commande.Parameters.Add("@civilite", SqlDbType.NVarChar, 20).Value = entraineur.Civilite;
                    commande.Parameters.Add("@ville", SqlDbType.NVarChar, 80).Value = entraineur.Localisation;
                    return commande.ExecuteNonQuery();
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }

        // REPERE A29 - ADEM - Supprime uniquement la ligne correspondant à @id.
        // ExecuteNonQuery renvoie le nombre de lignes supprimées ; la BLL attend 1.
        public static int Supprimer(int id)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = "DELETE FROM dbo.entraineur WHERE id_entraineur=@id";
                    commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    return commande.ExecuteNonQuery();
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }
        // REPERE E01 - ENZO - Ajout d'un entraîneur, avec récupération du code généré par SQL Server.
        public static int Ajouter(Entraineur entraineur)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = new SqlCommand())
                {
                    commande.Connection = connexion;
                    commande.CommandType = CommandType.Text;
                    commande.CommandText = @"INSERT INTO dbo.entraineur
                        (nom_entraineur,prenom_entraineur,date_nais_entraineur,civilite_entraineur,localisation_entraineur)
                        OUTPUT INSERTED.id_entraineur VALUES (@nom,@prenom,@date,@civilite,@localisation)";
                    // Les parametres transportent les valeurs saisies (TP ADO.NET).
                    commande.Parameters.Add(new SqlParameter("@nom", SqlDbType.NVarChar, 80));
                    commande.Parameters["@nom"].Value = entraineur.Nom;
                    commande.Parameters.Add(new SqlParameter("@prenom", SqlDbType.NVarChar, 80));
                    commande.Parameters["@prenom"].Value = entraineur.Prenom;
                    commande.Parameters.Add(new SqlParameter("@date", SqlDbType.Date));
                    commande.Parameters["@date"].Value = entraineur.DateNaissance;
                    commande.Parameters.Add(new SqlParameter("@civilite", SqlDbType.NVarChar, 20));
                    commande.Parameters["@civilite"].Value = entraineur.Civilite;
                    commande.Parameters.Add(new SqlParameter("@localisation", SqlDbType.NVarChar, 80));
                    commande.Parameters["@localisation"].Value = entraineur.Localisation;
                    // OUTPUT renvoie le code de la ligne qui vient d etre ajoutee.
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                    {
                        lecteur.Read();
                        int code = lecteur.GetInt32(0);
                        return code;
                    }
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }

    }
}
