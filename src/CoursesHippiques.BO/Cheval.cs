using System;

namespace CoursesHippiques.BO
{
    // Donnees d un cheval transportees entre les fenetres, les services et la base.
    public sealed class Cheval
    {
        public int Id { get; private set; }
        public string Nom { get; private set; }
        public DateTime DateNaissance { get; private set; }
        public string Couleur { get; private set; }
        public string Specialite { get; private set; }
        public string NomPere { get; private set; }
        public string NomMere { get; private set; }
        public string Sexe { get; private set; }
        public int IdProprietaire { get; private set; }
        public int IdEntraineur { get; private set; }
        public string Proprietaire { get; private set; }
        public string Entraineur { get; private set; }
        public int Age
        {
            get
            {
                int age = DateTime.Today.Year - DateNaissance.Year;
                return DateNaissance > DateTime.Today.AddYears(-age) ? age - 1 : age;
            }
        }

        public Cheval(int id, string nom, DateTime dateNaissance, string couleur,
            string specialite, string nomPere, string nomMere, string sexe,
            int idProprietaire, int idEntraineur, string proprietaire = "", string entraineur = "")
        {
            Id = id; Nom = nom; DateNaissance = dateNaissance.Date; Couleur = couleur;
            Specialite = specialite; NomPere = nomPere; NomMere = nomMere; Sexe = sexe;
            IdProprietaire = idProprietaire; IdEntraineur = idEntraineur;
            Proprietaire = proprietaire; Entraineur = entraineur;
        }
    }
}
