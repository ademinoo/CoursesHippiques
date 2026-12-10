using System;
using System.Data;
using System.Data.SqlClient;

namespace CoursesHippiques.DAL
{
    // Meme organisation que ConnexionBD dans le TP Developpement en couches.
    public class ConnexionBD
    {
        // REPERE A13 - Instance partagée suivant le modèle du TP.
        // static appartient à la classe ; chaineConnexion garde les paramètres du serveur.
        private static ConnexionBD uneConnexionBD;
        private SqlConnection maConnexion;
        private string chaineConnexion;

        // REPERE A14 - Constructeur privé : les appels passent par GetConnexionBD().
        private ConnexionBD()
        {
        }

        // REPERE A15 - Crée l'instance au premier appel puis renvoie celle qui existe déjà.
        public static ConnexionBD GetConnexionBD()
        {
            if (uneConnexionBD == null)
            {
                uneConnexionBD = new ConnexionBD();
            }
            return uneConnexionBD;
        }

        // REPERE A16 - Reçoit la chaîne transmise par la BLL.
        // Une chaîne vide est refusée ; la connexion précédente est fermée avant le changement.
        public void SetchaineConnexion(string chaine)
        {
            if (string.IsNullOrWhiteSpace(chaine))
            {
                throw new ArgumentException("La chaîne de connexion est obligatoire.");
            }
            CloseConnexion();
            chaineConnexion = chaine;
        }

        // REPERE A17 - Crée l'objet SQL si nécessaire, affecte sa chaîne, puis ouvre la connexion.
        // Retourne une connexion ouverte que le DAO utilisera pour sa commande.
        public SqlConnection GetSqlConnexion()
        {
            if (maConnexion == null)
            {
                maConnexion = new SqlConnection();
            }
            maConnexion.ConnectionString = chaineConnexion;
            if (maConnexion.State == ConnectionState.Closed)
            {
                maConnexion.Open();
            }
            return maConnexion;
        }

        // REPERE A18 - Ferme la connexion seulement si elle existe et est encore ouverte.
        public void CloseConnexion()
        {
            if (maConnexion != null && maConnexion.State != ConnectionState.Closed)
            {
                maConnexion.Close();
            }
        }
    }
}
