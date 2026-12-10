using System;
using System.Data;
using System.Data.SqlClient;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public class UtilisateurDAO
    {
        // REPERE A19 - ADEM - SELECT d'un compte à partir de son identifiant.
        // Retour : un objet Utilisateur si une ligne est trouvée, sinon null.
        public static Utilisateur RechercherParIdentifiant(string identifiant)
        {
            if (string.IsNullOrWhiteSpace(identifiant)
                || identifiant.Length > 80)
            {
                throw new ArgumentException("Identifiant invalide.");
            }

            SqlConnection connexion = ConnexionBD.GetConnexionBD().GetSqlConnexion();
            try
            {
                using (SqlCommand commande = connexion.CreateCommand())
                {
                    commande.CommandText = @"
                    SELECT id_utilisateur,
                           identifiant,
                           mot_de_passe,
                           role_utilisateur,
                           compte_actif
                    FROM dbo.utilisateur
                    WHERE identifiant = @identifiant;";

                    // REPERE A20 - La valeur est transmise dans un paramètre SQL de type texte, limité à 80 caractères.
                    // Elle n'est pas concaténée dans le texte de la requête.
                    commande.Parameters.Add(
                        "@identifiant",
                        SqlDbType.NVarChar,
                        80
                    ).Value = identifiant;


                    // REPERE A21 - ExecuteReader permet de lire les colonnes d'une ligne.
                    // Read() avance sur la première ligne ; GetInt32/GetString/GetBoolean lisent leurs types.
                    // Les indices 0 à 4 suivent l'ordre des colonnes du SELECT.
                    using (SqlDataReader lecteur = commande.ExecuteReader())
                    {
                        if (!lecteur.Read())
                            return null;

                        return new Utilisateur(
                            lecteur.GetInt32(0),
                            lecteur.GetString(1),
                            lecteur.GetString(2),
                            lecteur.GetString(3),
                            lecteur.GetBoolean(4)
                        );
                    }
                }
            }
            // REPERE A22 - Ce bloc s'exécute aussi après return ou après une erreur.
            // Il ferme la connexion ; les using libèrent la commande et le lecteur.
            finally
            {
                ConnexionBD.GetConnexionBD().CloseConnexion();
            }
        }
    }
}
