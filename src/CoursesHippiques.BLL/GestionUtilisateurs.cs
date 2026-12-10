using System;
using System.Configuration;
using CoursesHippiques.BO;
using CoursesHippiques.DAL;

namespace CoursesHippiques.BLL
{
    public class GestionUtilisateurs
    {
        // REPERE A32 - État partagé de la connexion applicative. null signifie : personne n'est connecté.
        // L'extérieur peut lire la session ; seule cette classe peut remplacer sa référence.
        public static SessionUtilisateur SessionCourante
        {
            get; private set;
        }

        // La GUI transmet la configuration a la BLL, qui la transmet a la DAL.
        // REPERE A33 - Relais GUI → BLL → DAL, comme dans le TP.
        // La configuration est lue au démarrage puis envoyée à ConnexionBD.
        public static void SetchaineConnexion(ConnectionStringSettings configuration)
        {
            if (configuration == null)
            {
                throw new ArgumentException("La configuration CoursesHippiques est absente.");
            }
            Deconnecter();
            ConnexionBD.GetConnexionBD().SetchaineConnexion(configuration.ConnectionString);
        }

        // REPERE A34 - Refuse un rôle qui ne fait pas partie des trois profils prévus.
        private static bool RoleConnu(string role)
        {
            return role == "administrateur" || role == "gestionnaire" || role == "consultant";
        }

        // REPERE A35 - ADEM - Vérifie la saisie et le compte, puis crée la session.
        // Un retour null indique une connexion refusée, et non une session valide.
        public static SessionUtilisateur Authentifier(string identifiant, string motDePasse)
        {
            Deconnecter();
            if (string.IsNullOrWhiteSpace(identifiant) || identifiant.Trim().Length > 80
                || string.IsNullOrEmpty(motDePasse))
            {
                return null;
            }

            // REPERE A36 - Le DAO lit le compte. La BLL décide ensuite si ce compte est autorisé à se connecter.
            Utilisateur utilisateur = UtilisateurDAO.RechercherParIdentifiant(identifiant.Trim());
            if (utilisateur == null)
            {
                return null;
            }
            if (!utilisateur.CompteActif || !RoleConnu(utilisateur.Role))
            {
                return null;
            }
            if (!VerificateurMotDePasse.Verifier(motDePasse, utilisateur.MotDePasseHache))
            {
                return null;
            }

            // REPERE A37 - La session ne garde que le code, l'identifiant et le rôle du compte vérifié.
            SessionCourante = new SessionUtilisateur(utilisateur.Id, utilisateur.Identifiant, utilisateur.Role);
            return SessionCourante;
        }

        // REPERE A38 - Supprime l'identité connectée en remplaçant la session par null.
        public static void Deconnecter()
        {
            SessionCourante = null;
        }

        // REPERE A39 - ADEM - false : lecture ; true : écriture.
        // Relit le compte pour prendre en compte sa désactivation ou un changement de rôle.
        // Le consultant est refusé pour les écritures, même sans passer par l'interface.
        public static void ExigerAcces(bool ecriture)
        {
            if (SessionCourante == null)
            {
                throw new UnauthorizedAccessException("Connecte-toi pour accéder aux données.");
            }
            Utilisateur compte = UtilisateurDAO.RechercherParIdentifiant(SessionCourante.Identifiant);
            if (compte == null || !compte.CompteActif || !RoleConnu(compte.Role)
                || compte.Id != SessionCourante.IdUtilisateur || compte.Role != SessionCourante.Role)
            {
                Deconnecter();
                throw new UnauthorizedAccessException("Le compte a changé. Reconnecte-toi.");
            }
            if (ecriture && compte.Role == "consultant")
            {
                throw new UnauthorizedAccessException("Ton compte permet uniquement la consultation.");
            }
        }
    }
}
