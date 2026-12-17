using System;

namespace CoursesHippiques.BO
{
    // REPERE A10 - Fiche métier transportée entre GUI, BLL et DAL.
    // Chaque relation est portée par un objet. Son Id sert de clé étrangère en base.
    // get permet de lire ; private set réserve l'affectation à cette classe.
    public class Cheval
    {
        public int Id
        {
            get; private set;
        }
        public string Nom
        {
            get; private set;
        }
        public DateTime DateNaissance
        {
            get; private set;
        }
        public string Couleur
        {
            get; private set;
        }
        public string Specialite
        {
            get; private set;
        }
        public string NomPere
        {
            get; private set;
        }
        public string NomMere
        {
            get; private set;
        }
        public string Sexe
        {
            get; private set;
        }
        public Proprietaire Proprietaire
        {
            get; private set;
        }
        public Entraineur Entraineur
        {
            get; private set;
        }

        // REPERE A11 - Âge calculé, non stocké séparément.
        // On retire un an si l'anniversaire n'est pas encore passé cette année.
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - DateNaissance.Year;
                if (DateNaissance > DateTime.Today.AddYears(-age))
                {
                    age--;
                }
                return age;
            }
        }

        // REPERE A12 - Construit un objet en recopiant les paramètres dans les propriétés.
        // Un code 0 représente une nouvelle fiche avant son insertion par SQL Server.
        public Cheval(int id, string nom, DateTime dateNaissance, string couleur,
            string specialite, string nomPere, string nomMere, string sexe,
            Proprietaire proprietaire, Entraineur entraineur)
        {
            Id = id;
            Nom = nom;
            DateNaissance = dateNaissance.Date;
            Couleur = couleur;
            Specialite = specialite;
            NomPere = nomPere;
            NomMere = nomMere;
            Sexe = sexe;
            Proprietaire = proprietaire ?? throw new ArgumentNullException(nameof(proprietaire));
            Entraineur = entraineur ?? throw new ArgumentNullException(nameof(entraineur));
        }
    }
}
