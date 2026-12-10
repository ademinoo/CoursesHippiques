using System;

namespace CoursesHippiques.BO
{
    // REPERE A08 - Objet métier : hérite des données communes de Personne.
    // Le constructeur appelle base(...) ; il ne fait aucune requête SQL.
    public class Entraineur : Personne
    {
        public string Localisation
        {
            get; private set;
        }

        public Entraineur(int id, string nom, string prenom,
            DateTime dateNaissance, string civilite, string localisation)
            : base(id, nom, prenom, dateNaissance, civilite)
        {
            Localisation = localisation;
        }
    }
}
