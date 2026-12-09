using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public sealed class ProprietaireDAO
    {
        private readonly FabriqueConnexion fabrique;
        public ProprietaireDAO(FabriqueConnexion fabrique) { this.fabrique = fabrique; }

        public List<Proprietaire> Lister()
        {
            var resultat = new List<Proprietaire>();
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = @"SELECT id_proprietaire,nom_proprietaire,prenom_proprietaire,
                    date_nais_proprietaire,civilite_proprietaire FROM dbo.proprietaire
                    ORDER BY nom_proprietaire,prenom_proprietaire,id_proprietaire";
                connexion.Open();
                using (var lecteur = commande.ExecuteReader())
                    while (lecteur.Read())
                        resultat.Add(new Proprietaire(lecteur.GetInt32(0), lecteur.GetString(1),
                            lecteur.GetString(2), lecteur.GetDateTime(3), lecteur.GetString(4)));
            }
            return resultat;
        }

        public bool Existe(int id)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = "SELECT COUNT(*) FROM dbo.proprietaire WHERE id_proprietaire=@id";
                commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connexion.Open();
                return (int)commande.ExecuteScalar() == 1;
            }
        }
    }
}
