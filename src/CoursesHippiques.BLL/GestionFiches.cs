using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CoursesHippiques.BO;
using CoursesHippiques.DAL;

namespace CoursesHippiques.BLL
{
    public sealed class GestionFiches
    {
        private readonly AuthentificationService authentification;
        private readonly ProprietaireDAO proprietaires;
        private readonly EntraineurDAO entraineurs;
        private readonly ChevalDAO chevaux;

        public GestionFiches(AuthentificationService authentification, ProprietaireDAO proprietaires,
            EntraineurDAO entraineurs, ChevalDAO chevaux)
        {
            this.authentification = authentification; this.proprietaires = proprietaires;
            this.entraineurs = entraineurs; this.chevaux = chevaux;
        }

        public List<Proprietaire> ListerProprietaires()
        { authentification.ExigerAcces(false); return AccesDonnees.Executer(() => proprietaires.Lister()); }
        public List<Entraineur> ListerEntraineurs()
        { authentification.ExigerAcces(false); return AccesDonnees.Executer(() => entraineurs.Lister()); }
        public List<Cheval> ListerChevaux()
        { authentification.ExigerAcces(false); return AccesDonnees.Executer(() => chevaux.Lister()); }

        private static string Texte(string valeur, int maximum, string champ)
        {
            if (string.IsNullOrWhiteSpace(valeur) || valeur.Trim().Length > maximum)
                throw new RegleMetierException(champ + " est obligatoire et limité à " + maximum + " caractères.");
            return valeur.Trim();
        }

        public int AjouterCheval(Cheval cheval)
        {
            authentification.ExigerAcces(true);
            if (cheval == null) throw new RegleMetierException("Renseigne la fiche du cheval.");
            string specialite = Texte(cheval.Specialite, 20, "La spécialité");
            if (specialite.Equals("Galop", StringComparison.OrdinalIgnoreCase)
                || specialite.Equals("Plat", StringComparison.OrdinalIgnoreCase)) specialite = "Plat";
            else if (specialite.Equals("Obstacles", StringComparison.OrdinalIgnoreCase)
                || specialite.Equals("Obstacle", StringComparison.OrdinalIgnoreCase)) specialite = "Obstacle";
            else if (specialite.Equals("Trot", StringComparison.OrdinalIgnoreCase)) specialite = "Trot";
            else throw new RegleMetierException("Choisis Plat (galop), Obstacle ou Trot.");
            string sexe = Texte(cheval.Sexe, 20, "Le sexe");
            if (sexe.Equals("Mâle", StringComparison.OrdinalIgnoreCase)) sexe = "Mâle";
            else if (sexe.Equals("Femelle", StringComparison.OrdinalIgnoreCase)) sexe = "Femelle";
            else throw new RegleMetierException("Choisis Mâle ou Femelle.");
            if (cheval.DateNaissance.Date > DateTime.Today)
                throw new RegleMetierException("La naissance ne peut pas être dans le futur.");
            if (cheval.IdProprietaire <= 0 || cheval.IdEntraineur <= 0)
                throw new RegleMetierException("Choisis un propriétaire et un entraîneur.");
            var valide = new Cheval(0, Texte(cheval.Nom, 80, "Le nom"), cheval.DateNaissance,
                Texte(cheval.Couleur, 20, "La couleur"), specialite,
                Texte(cheval.NomPere, 80, "Le père"), Texte(cheval.NomMere, 80, "La mère"),
                sexe, cheval.IdProprietaire, cheval.IdEntraineur);
            return AccesDonnees.Executer(() =>
            {
                if (!proprietaires.Existe(valide.IdProprietaire) || !entraineurs.Existe(valide.IdEntraineur))
                    throw new RegleMetierException("Une personne sélectionnée n'existe plus. Actualise les listes.");
                try { return chevaux.Ajouter(valide); }
                catch (SqlException erreur) when (erreur.Number == 547)
                { throw new RegleMetierException("Une personne sélectionnée a été supprimée. Actualise les listes."); }
            });
        }

        public void SupprimerEntraineur(int id)
        {
            authentification.ExigerAcces(true);
            if (id <= 0) throw new RegleMetierException("Sélectionne un entraîneur.");
            AccesDonnees.Executer(() =>
            {
                if (entraineurs.CompterChevaux(id) > 0)
                    throw new RegleMetierException("Suppression refusée : cet entraîneur possède encore des chevaux. Réaffecte-les d'abord.");
                try
                {
                    if (entraineurs.Supprimer(id) != 1)
                        throw new RegleMetierException("Cet entraîneur a déjà été supprimé. Actualise la liste.");
                }
                catch (SqlException erreur) when (erreur.Number == 547)
                { throw new RegleMetierException("Suppression refusée : un cheval utilise cet entraîneur."); }
                return true;
            });
        }
    }
}
