using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public class ChevalDAO
    {
        // REPERE A30 - COMMUN - Lit les chevaux et joint les propriétaires/entraîneurs pour afficher leurs noms.
        // Les identifiants restent conservés dans le BO pour les relations SQL.
        public static List<Cheval> Lister()
        {
            List<Cheval> resultat = new List<Cheval>();
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"SELECT c.id_cheval,c.nom_cheval,c.date_nais_cheval,c.couleur_cheval,
                    c.specialite_cheval,c.nom_pere_cheval,c.nom_mere_cheval,c.sexe_cheval,
                    c.id_proprietaire,c.id_entraineur,p.prenom_proprietaire+' '+p.nom_proprietaire,
                    e.prenom_entraineur+' '+e.nom_entraineur FROM dbo.cheval c
                    JOIN dbo.proprietaire p ON p.id_proprietaire=c.id_proprietaire
                    JOIN dbo.entraineur e ON e.id_entraineur=c.id_entraineur ORDER BY c.nom_cheval,c.id_cheval";
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                        while (lecteur.Read())
                            resultat.Add(new Cheval(lecteur.GetInt32(0), lecteur.GetString(1), lecteur.GetDateTime(2),
                                lecteur.GetString(3), lecteur.GetString(4), lecteur.GetString(5), lecteur.GetString(6),
                                lecteur.GetString(7), lecteur.GetInt32(8), lecteur.GetInt32(9),
                                lecteur.GetString(10), lecteur.GetString(11)));
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
            return resultat;
        }

        // REPERE X02 - AXEL - Vérification utilisée pour protéger un cheval engagé avant suppression.
        public static int CompterEngagements(int id)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = "SELECT COUNT(*) FROM dbo.engagement WHERE id_cheval=@id";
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

        // REPERE X03 - AXEL - Suppression d'un cheval ; distincte de la suppression d'entraîneur d'Adem.
        public static int Supprimer(int id)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = "DELETE FROM dbo.cheval WHERE id_cheval=@id";
                    commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                    return commande.ExecuteNonQuery();
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }

        // REPERE A31 - ADEM - INSERT paramétré de la fiche.
        // OUTPUT INSERTED.id_cheval renvoie la clé générée par IDENTITY ; le lecteur la récupère.
        public static int Ajouter(Cheval cheval)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"INSERT INTO dbo.cheval
                    (nom_cheval,date_nais_cheval,couleur_cheval,specialite_cheval,nom_pere_cheval,
                    nom_mere_cheval,sexe_cheval,id_proprietaire,id_entraineur)
                    OUTPUT INSERTED.id_cheval VALUES (@nom,@date,@couleur,@specialite,@pere,@mere,@sexe,@proprietaire,@entraineur)";
                    commande.Parameters.Add("@nom", SqlDbType.NVarChar, 80).Value = cheval.Nom;
                    commande.Parameters.Add("@date", SqlDbType.Date).Value = cheval.DateNaissance;
                    commande.Parameters.Add("@couleur", SqlDbType.NVarChar, 20).Value = cheval.Couleur;
                    commande.Parameters.Add("@specialite", SqlDbType.NVarChar, 20).Value = cheval.Specialite;
                    commande.Parameters.Add("@pere", SqlDbType.NVarChar, 80).Value = cheval.NomPere;
                    commande.Parameters.Add("@mere", SqlDbType.NVarChar, 80).Value = cheval.NomMere;
                    commande.Parameters.Add("@sexe", SqlDbType.NVarChar, 20).Value = cheval.Sexe;
                    commande.Parameters.Add("@proprietaire", SqlDbType.Int).Value = cheval.IdProprietaire;
                    commande.Parameters.Add("@entraineur", SqlDbType.Int).Value = cheval.IdEntraineur;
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
        // REPERE E02 - ENZO - UPDATE d'un cheval existant ; @id conserve son identifiant.
        public static int Modifier(Cheval cheval)
        {
            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = new SqlCommand())
                {
                    commande.Connection = connexion;
                    commande.CommandType = CommandType.Text;
                    commande.CommandText = @"UPDATE dbo.cheval SET nom_cheval=@nom,
                        date_nais_cheval=@date,couleur_cheval=@couleur,specialite_cheval=@specialite,
                        nom_pere_cheval=@pere,nom_mere_cheval=@mere,sexe_cheval=@sexe,
                        id_proprietaire=@proprietaire,id_entraineur=@entraineur WHERE id_cheval=@id";
                    // Le WHERE limite la modification au cheval choisi.
                    commande.Parameters.Add(new SqlParameter("@id", SqlDbType.Int));
                    commande.Parameters["@id"].Value = cheval.Id;
                    // Les parametres transportent les valeurs saisies (TP ADO.NET).
                    commande.Parameters.Add(new SqlParameter("@nom", SqlDbType.NVarChar, 80));
                    commande.Parameters["@nom"].Value = cheval.Nom;
                    commande.Parameters.Add(new SqlParameter("@date", SqlDbType.Date));
                    commande.Parameters["@date"].Value = cheval.DateNaissance;
                    commande.Parameters.Add(new SqlParameter("@couleur", SqlDbType.NVarChar, 20));
                    commande.Parameters["@couleur"].Value = cheval.Couleur;
                    commande.Parameters.Add(new SqlParameter("@specialite", SqlDbType.NVarChar, 20));
                    commande.Parameters["@specialite"].Value = cheval.Specialite;
                    commande.Parameters.Add(new SqlParameter("@pere", SqlDbType.NVarChar, 80));
                    commande.Parameters["@pere"].Value = cheval.NomPere;
                    commande.Parameters.Add(new SqlParameter("@mere", SqlDbType.NVarChar, 80));
                    commande.Parameters["@mere"].Value = cheval.NomMere;
                    commande.Parameters.Add(new SqlParameter("@sexe", SqlDbType.NVarChar, 20));
                    commande.Parameters["@sexe"].Value = cheval.Sexe;
                    commande.Parameters.Add(new SqlParameter("@proprietaire", SqlDbType.Int));
                    commande.Parameters["@proprietaire"].Value = cheval.IdProprietaire;
                    commande.Parameters.Add(new SqlParameter("@entraineur", SqlDbType.Int));
                    commande.Parameters["@entraineur"].Value = cheval.IdEntraineur;
                    // ExecuteNonQuery renvoie le nombre de lignes modifiees.
                    int nbLignes = commande.ExecuteNonQuery();
                    return nbLignes;
                }
            }
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }

    }
}
