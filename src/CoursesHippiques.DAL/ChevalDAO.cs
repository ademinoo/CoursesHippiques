using System.Collections.Generic;
using System.Data;
using CoursesHippiques.BO;

namespace CoursesHippiques.DAL
{
    public sealed class ChevalDAO
    {
        private readonly FabriqueConnexion fabrique;
        public ChevalDAO(FabriqueConnexion fabrique) { this.fabrique = fabrique; }

        public List<Cheval> Lister()
        {
            var resultat = new List<Cheval>();
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = @"SELECT c.id_cheval,c.nom_cheval,c.date_nais_cheval,c.couleur_cheval,
                    c.specialite_cheval,c.nom_pere_cheval,c.nom_mere_cheval,c.sexe_cheval,
                    c.id_proprietaire,c.id_entraineur,p.prenom_proprietaire+' '+p.nom_proprietaire,
                    e.prenom_entraineur+' '+e.nom_entraineur FROM dbo.cheval c
                    JOIN dbo.proprietaire p ON p.id_proprietaire=c.id_proprietaire
                    JOIN dbo.entraineur e ON e.id_entraineur=c.id_entraineur ORDER BY c.nom_cheval,c.id_cheval";
                connexion.Open();
                using (var lecteur = commande.ExecuteReader())
                    while (lecteur.Read())
                        resultat.Add(new Cheval(lecteur.GetInt32(0), lecteur.GetString(1), lecteur.GetDateTime(2),
                            lecteur.GetString(3), lecteur.GetString(4), lecteur.GetString(5), lecteur.GetString(6),
                            lecteur.GetString(7), lecteur.GetInt32(8), lecteur.GetInt32(9),
                            lecteur.GetString(10), lecteur.GetString(11)));
            }
            return resultat;
        }

        public int CompterEngagements(int id)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = "SELECT COUNT(*) FROM dbo.engagement WHERE id_cheval=@id";
                commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connexion.Open();
                return (int)commande.ExecuteScalar();
            }
        }

        public int Supprimer(int id)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
            {
                commande.CommandText = "DELETE FROM dbo.cheval WHERE id_cheval=@id";
                commande.Parameters.Add("@id", SqlDbType.Int).Value = id;
                connexion.Open();
                return commande.ExecuteNonQuery();
            }
        }

        public int Ajouter(Cheval cheval)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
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
                connexion.Open();
                return (int)commande.ExecuteScalar();
            }
        }

        // Met a jour uniquement le cheval qui porte ce code (WHERE id_cheval=@id).
        // Retourne le nombre de lignes modifiees : 0 si le cheval n existe plus.
        public int Modifier(Cheval cheval)
        {
            using (var connexion = fabrique.CreerConnexion())
            using (var commande = connexion.CreateCommand())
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
                connexion.Open();
                return commande.ExecuteNonQuery();
            }
        }
    }
}
