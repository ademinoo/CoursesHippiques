using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public class ProprietaireDAO
    {
        // REPERE A23 - ADEM - Lit les propriétaires et construit une liste d'objets BO.
        // La boucle Read ajoute un objet par ligne SQL ; ORDER BY prépare l'ordre d'affichage.
        public static List<Proprietaire> Lister()
        {
            List<Proprietaire> resultat = new List<Proprietaire>();
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"SELECT id_proprietaire,nom_proprietaire,prenom_proprietaire,
                    date_nais_proprietaire,civilite_proprietaire FROM dbo.proprietaire
                    ORDER BY nom_proprietaire,prenom_proprietaire,id_proprietaire";
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                        while (lecteur.Read())
                            resultat.Add(new Proprietaire(lecteur.GetInt32(0), lecteur.GetString(1),
                                lecteur.GetString(2), lecteur.GetDateTime(3), lecteur.GetString(4)));
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
            return resultat;
        }

        // REPERE A24 - Vérifie une référence avant l'ajout d'un cheval.
        // ExecuteReader et Read lisent le COUNT : 1 signifie que le propriétaire existe.
        public static bool Existe(int id)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = "SELECT COUNT(*) FROM dbo.proprietaire WHERE id_proprietaire=@id";
                    commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    // Lire la première ligne du résultat avec la méthode du cours.
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                    {
                        if (lecteur.Read())
                        {
                            return lecteur.GetInt32(0) == 1;
                        }
                    }
                    return false;
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }
    }
}
