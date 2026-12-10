using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CoursesHippiques.BO;
using CoursesHippiques.DAL;

namespace CoursesHippiques.BLL
{
    // Regles metier : controle les droits et les donnees avant d appeler les DAO.
    // Les DAO sont les classes qui executent les requetes SQL.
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

        // Refuse un texte vide ou trop long, puis retire les espaces aux extremites.
        private static string Texte(string valeur, int maximum, string champ)
        {
            if (string.IsNullOrWhiteSpace(valeur) || valeur.Trim().Length > maximum)
                throw new RegleMetierException(champ + " est obligatoire et limité à " + maximum + " caractères.");
            return valeur.Trim();
        }

        public int AjouterCheval(Cheval cheval)
        {
            // Une ecriture exige une session avec le droit de modifier les donnees.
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

        public void ModifierEntraineur(Entraineur entraineur)
        {
            authentification.ExigerAcces(true);
            if (entraineur == null || entraineur.Id <= 0)
                throw new RegleMetierException("Sélectionne un entraîneur.");
            if (entraineur.DateNaissance > DateTime.Today || entraineur.DateNaissance < new DateTime(1753, 1, 1))
                throw new RegleMetierException("La date de naissance doit être comprise entre le 01/01/1753 et aujourd'hui.");
            if (entraineur.Civilite != "M" && entraineur.Civilite != "Mme")
                throw new RegleMetierException("Choisis M ou Mme.");
            var valide = new Entraineur(entraineur.Id, Texte(entraineur.Nom, 80, "Le nom"),
                Texte(entraineur.Prenom, 80, "Le prénom"), entraineur.DateNaissance, entraineur.Civilite,
                Texte(entraineur.Localisation, 80, "La localisation"));
            AccesDonnees.Executer(() =>
            {
                if (entraineurs.Modifier(valide) != 1)
                    throw new RegleMetierException("Cet entraîneur n'existe plus. Actualise la liste.");
                return true;
            });
        }

        public void SupprimerCheval(int id)
        {
            authentification.ExigerAcces(true);
            if (id <= 0) throw new RegleMetierException("Sélectionne un cheval.");
            AccesDonnees.Executer(() =>
            {
                if (chevaux.CompterEngagements(id) > 0)
                    throw new RegleMetierException("Suppression refusée : ce cheval possède des engagements.");
                // La clé étrangère protège aussi contre un engagement ajouté entre les deux requêtes.
                try
                {
                    if (chevaux.Supprimer(id) != 1)
                        throw new RegleMetierException("Ce cheval a déjà été supprimé. Actualise la liste.");
                }
                catch (SqlException erreur) when (erreur.Number == 547)
                { throw new RegleMetierException("Suppression refusée : ce cheval est utilisé par un engagement."); }
                return true;
            });
        }


        // Lot Enzo : valide les nouvelles valeurs et conserve le code du cheval.
        public void ModifierCheval(Cheval cheval)
        {
            // Une ecriture exige une session avec le droit de modifier les donnees.
            authentification.ExigerAcces(true);
            if (cheval == null) throw new RegleMetierException("Renseigne la fiche du cheval.");
            if (cheval.Id <= 0) throw new RegleMetierException("Sélectionne un cheval.");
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
            var valide = new Cheval(cheval.Id, Texte(cheval.Nom, 80, "Le nom"), cheval.DateNaissance,
                Texte(cheval.Couleur, 20, "La couleur"), specialite,
                Texte(cheval.NomPere, 80, "Le père"), Texte(cheval.NomMere, 80, "La mère"),
                sexe, cheval.IdProprietaire, cheval.IdEntraineur);
            AccesDonnees.Executer(() =>
            {
                if (!proprietaires.Existe(valide.IdProprietaire) || !entraineurs.Existe(valide.IdEntraineur))
                    throw new RegleMetierException("Une personne sélectionnée n'existe plus. Actualise les listes.");
                try
                {
                    if (chevaux.Modifier(valide) != 1)
                        throw new RegleMetierException("Ce cheval a été supprimé. Actualise la liste.");
                    return true;
                }
                catch (SqlException erreur) when (erreur.Number == 547)
                { throw new RegleMetierException("Une personne sélectionnée a été supprimée. Actualise les listes."); }
            });
        }

        // Lot Enzo : valide la fiche et retourne le code cree par SQL Server.
        public int AjouterEntraineur(Entraineur entraineur)
        {
            // Une ecriture exige une session avec le droit de modifier les donnees.
            authentification.ExigerAcces(true);
            if (entraineur == null) throw new RegleMetierException("Renseigne la fiche de l'entraîneur.");
            if (entraineur.DateNaissance.Date > DateTime.Today)
                throw new RegleMetierException("La naissance ne peut pas être dans le futur.");
            string civilite = Texte(entraineur.Civilite, 20, "La civilité");
            if (civilite != "M" && civilite != "Mme")
                throw new RegleMetierException("Choisis M ou Mme.");
            var valide = new Entraineur(0, Texte(entraineur.Nom, 80, "Le nom"),
                Texte(entraineur.Prenom, 80, "Le prénom"), entraineur.DateNaissance, civilite,
                Texte(entraineur.Localisation, 80, "La localisation"));
            return AccesDonnees.Executer(() => entraineurs.Ajouter(valide));
        }

        public void SupprimerEntraineur(int id)
        {
            // Une ecriture exige une session avec le droit de modifier les donnees.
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
