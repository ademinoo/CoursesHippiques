using System;

namespace CoursesHippiques.BO
{
    // REPERE A07 - Objet métier : hérite des données communes de Personne.
    // Le constructeur appelle base(...) ; il ne fait aucune requête SQL.
    public class Proprietaire : Personne
    {


        public Proprietaire(int id, string nom, string prenom,
            DateTime dateNaissance, string civilite)
            : base(id, nom, prenom, dateNaissance, civilite)
        {

        }
    }
}
