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
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"UPDATE dbo.cheval SET nom_cheval=@nom,
                    date_nais_cheval=@date,couleur_cheval=@couleur,specialite_cheval=@specialite,
                    nom_pere_cheval=@pere,nom_mere_cheval=@mere,sexe_cheval=@sexe,
                    id_proprietaire=@proprietaire,id_entraineur=@entraineur WHERE id_cheval=@id";
                    commande.Parameters.Add("@id", SqlDbType.Int).Value = cheval.Id;
                    commande.Parameters.Add("@nom", SqlDbType.NVarChar, 80).Value = cheval.Nom;
                    commande.Parameters.Add("@date", SqlDbType.Date).Value = cheval.DateNaissance;
                    commande.Parameters.Add("@couleur", SqlDbType.NVarChar, 20).Value = cheval.Couleur;
                    commande.Parameters.Add("@specialite", SqlDbType.NVarChar, 20).Value = cheval.Specialite;
                    commande.Parameters.Add("@pere", SqlDbType.NVarChar, 80).Value = cheval.NomPere;
                    commande.Parameters.Add("@mere", SqlDbType.NVarChar, 80).Value = cheval.NomMere;
                    commande.Parameters.Add("@sexe", SqlDbType.NVarChar, 20).Value = cheval.Sexe;
                    commande.Parameters.Add("@proprietaire", SqlDbType.Int).Value = cheval.IdProprietaire;
                    commande.Parameters.Add("@entraineur", SqlDbType.Int).Value = cheval.IdEntraineur;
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
