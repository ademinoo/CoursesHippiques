using System.Collections.Generic;
using System.Data;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public sealed class EntraineurDAO
    {
        private readonly FabriqueConnexion fabrique;
        public EntraineurDAO(FabriqueConnexion fabrique) { this.fabrique = fabrique; }

        public List<Entraineur> Lister()
        {
            var resultat = new List<Entraineur>();
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = @"SELECT id_entraineur,nom_entraineur,prenom_entraineur,
                    date_nais_entraineur,civilite_entraineur,localisation_entraineur
                    FROM dbo.entraineur ORDER BY nom_entraineur,prenom_entraineur,id_entraineur";
                connexion.Open();
                using (var lecteur = commande.ExecuteReader())
                    while (lecteur.Read())
                        resultat.Add(new Entraineur(lecteur.GetInt32(0), lecteur.GetString(1),
                            lecteur.GetString(2), lecteur.GetDateTime(3), lecteur.GetString(4), lecteur.GetString(5)));
            }
            return resultat;
        }

        // Ajoute une ligne en base et retourne son code genere automatiquement.
        // Les parametres transmettent les valeurs sans les coller dans le texte SQL.
        public int Ajouter(Entraineur entraineur)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = @"INSERT INTO dbo.entraineur
                    (nom_entraineur,prenom_entraineur,date_nais_entraineur,civilite_entraineur,localisation_entraineur)
                    OUTPUT INSERTED.id_entraineur VALUES (@nom,@prenom,@date,@civilite,@localisation)";
                commande.Parameters.Add("@nom", SqlDbType.NVarChar, 80).Value = entraineur.Nom;
                commande.Parameters.Add("@prenom", SqlDbType.NVarChar, 80).Value = entraineur.Prenom;
                commande.Parameters.Add("@date", SqlDbType.Date).Value = entraineur.DateNaissance;
                commande.Parameters.Add("@civilite", SqlDbType.NVarChar, 20).Value = entraineur.Civilite;
                commande.Parameters.Add("@localisation", SqlDbType.NVarChar, 80).Value = entraineur.Localisation;
                connexion.Open();
                return (int)commande.ExecuteScalar();
            }
        }

        private int Compter(string sql, int id)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = sql;
                commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connexion.Open();
                return (int)commande.ExecuteScalar();
            }
        }

        public bool Existe(int id)
        { return Compter("SELECT COUNT(*) FROM dbo.entraineur WHERE id_entraineur=@id", id) == 1; }
        public int CompterChevaux(int id)
        { return Compter("SELECT COUNT(*) FROM dbo.cheval WHERE id_entraineur=@id", id); }

        public int Modifier(Entraineur entraineur)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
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
                connexion.Open();
                return commande.ExecuteNonQuery();
            }
        }

        public int Supprimer(int id)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = "DELETE FROM dbo.entraineur WHERE id_entraineur=@id";
                commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connexion.Open();
                return commande.ExecuteNonQuery();
            }
        }
    }
}
