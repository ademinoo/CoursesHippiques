using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using CoursesHippiques.BO;
using CoursesHippiques.DAL;

namespace CoursesHippiques.BLL
{
    public class GestionFicheEntraineur
    {
        // REPERE A45 - ADEM - Vérifie le droit de lecture puis demande les propriétaires à la DAL.
        public static List<Proprietaire> ListerProprietaires()
        {
            GestionUtilisateurs.ExigerAcces(false);
            return ProprietaireDAO.Lister();
        }

        // REPERE A46 - COMMUN - Vérifie le droit de lecture puis demande les entraîneurs à la DAL.
        public static List<Entraineur> ListerEntraineurs()
        {
            GestionUtilisateurs.ExigerAcces(false);
            return EntraineurDAO.Lister();
        }

        // REPERE A48 - Contrôle commun : valeur non vide, longueur maximale, puis Trim.
        // Une exception interrompt l’action ; aucune insertion ne doit suivre une saisie invalide.
        private static string Texte(string valeur, int maximum, string champ)
        {
            if (string.IsNullOrWhiteSpace(valeur) || valeur.Trim().Length > maximum)
                throw new ArgumentException(champ + " est obligatoire et limité à " + maximum + " caractères.");
            return valeur.Trim();
        }

        // REPERE X04 - AXEL - Règles de modification d’un entraîneur.
        public static void ModifierEntraineur(Entraineur entraineur)
        {
            GestionUtilisateurs.ExigerAcces(true);
            if (entraineur == null || entraineur.Id <= 0)
                throw new ArgumentException("Sélectionne un entraîneur.");
            if (entraineur.DateNaissance > DateTime.Today || entraineur.DateNaissance < new DateTime(1753, 1, 1))
                throw new ArgumentException("La date de naissance doit être comprise entre le 01/01/1753 et aujourd'hui.");
            if (entraineur.Civilite != "M" && entraineur.Civilite != "Mme")
                throw new ArgumentException("Choisis M ou Mme.");
            Entraineur valide = new Entraineur(entraineur.Id, Texte(entraineur.Nom, 80, "Le nom"),
                Texte(entraineur.Prenom, 80, "Le prénom"), entraineur.DateNaissance, entraineur.Civilite,
                Texte(entraineur.Localisation, 80, "La localisation"));
            if (EntraineurDAO.Modifier(valide) != 1)
                throw new ArgumentException("Cet entraîneur n'existe plus. Actualise la liste.");
        }

        // REPERE A50 - ADEM - Refuse un entraîneur utilisé, puis appelle le DELETE paramétré.
        // La clé étrangère SQL protège aussi le cas où une liaison apparaît entre contrôle et suppression.
        public static void SupprimerEntraineur(int id)
        {
            GestionUtilisateurs.ExigerAcces(true);
            if (id <= 0)
                throw new ArgumentException("Sélectionne un entraîneur.");
            if (EntraineurDAO.CompterChevaux(id) > 0)
                throw new ArgumentException("Suppression refusée : cet entraîneur possède encore des chevaux. Réaffecte-les d'abord.");
            try
            {
                if (EntraineurDAO.Supprimer(id) != 1)
                    throw new ArgumentException("Cet entraîneur a déjà été supprimé. Actualise la liste.");
            }
            catch (SqlException erreur)
            {
                if (erreur.Number == 547)
                {
                    throw new ArgumentException("Suppression refusée : un cheval utilise cet entraîneur.");
                }
                throw;
            }
        }

        // REPERE E04 - ENZO - Règles d’ajout d’un entraîneur.
        public static int AjouterEntraineur(Entraineur entraineur)
        {
            // Une ecriture exige une session avec le droit de modifier les donnees.
            GestionUtilisateurs.ExigerAcces(true);
            if (entraineur == null) throw new ArgumentException("Renseigne la fiche de l'entraîneur.");
            if (entraineur.DateNaissance.Date > DateTime.Today)
                throw new ArgumentException("La naissance ne peut pas être dans le futur.");
            string civilite = Texte(entraineur.Civilite, 20, "La civilité");
            if (civilite != "M" && civilite != "Mme")
                throw new ArgumentException("Choisis M ou Mme.");
            // Le code 0 indique une nouvelle fiche. SQL cree le vrai code.
            Entraineur valide = new Entraineur(0, Texte(entraineur.Nom, 80, "Le nom"),
                Texte(entraineur.Prenom, 80, "Le prénom"), entraineur.DateNaissance, civilite,
                Texte(entraineur.Localisation, 80, "La localisation"));
            try
            {
                // Transmet la fiche a la DAL et recupere le code cree.
                int code = EntraineurDAO.Ajouter(valide);
                return code;
            }
            catch (SqlException erreur)
            {
                System.Diagnostics.Trace.TraceError("SQL : erreur numéro {0}", erreur.Number);
                throw;
            }
        }

    }
}
