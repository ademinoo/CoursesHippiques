using System;

namespace CoursesHippiques.BO
{
    // Classe commune aux personnes du domaine, sans table SQL supplémentaire.
    // REPERE A04 - Base commune des propriétaires, entraîneurs et jockeys.
    // abstract interdit new Personne(...) ; on construit une classe dérivée.
    public abstract class Personne
    {
        public int Id
        {
            get; private set;
        }
        public string Nom
        {
            get; private set;
        }
        public string Prenom
        {
            get; private set;
        }
        public DateTime DateNaissance
        {
            get; private set;
        }
        public string Civilite
        {
            get; private set;
        }

        public string NomComplet
        {
            get { return Prenom + " " + Nom; }
        }

        // REPERE A05 - Valeur calculée pour les listes déroulantes.
        // Le code affiché permet de distinguer deux personnes de mêmes nom et prénom.
        public string Libelle
        {
            get
            {
                return NomComplet + " (#" + Id + ")";
            }
        }

        // REPERE A06 - protected : constructeur accessible aux classes dérivées.
        // Date enlève l'heure ; les classes filles appellent ce constructeur avec base(...).
        protected Personne(int id, string nom, string prenom,
            DateTime dateNaissance, string civilite)
        {
            Id = id;
            Nom = nom;
            Prenom = prenom;
            DateNaissance = dateNaissance.Date;
            Civilite = civilite;
        }
    }
}
