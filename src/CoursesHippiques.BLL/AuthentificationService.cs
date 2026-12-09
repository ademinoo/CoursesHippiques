using System;
using CoursesHippiques.BO;
using CoursesHippiques.DAL;

namespace CoursesHippiques.BLL
{
    public sealed class AuthentificationService
    {
        private readonly UtilisateurDAO utilisateurs;
        public SessionUtilisateur SessionCourante { get; private set; }

        public AuthentificationService(UtilisateurDAO utilisateurs)
        {
            if (utilisateurs == null) throw new ArgumentNullException(nameof(utilisateurs));
            this.utilisateurs = utilisateurs;
        }

        private static bool RoleConnu(string role)
        { return role == "administrateur" || role == "gestionnaire" || role == "consultant"; }

        public SessionUtilisateur Authentifier(string identifiant, string motDePasse)
        {
            Deconnecter();
            if (string.IsNullOrWhiteSpace(identifiant) || identifiant.Trim().Length > 80
                || string.IsNullOrEmpty(motDePasse)) return null;
            return AccesDonnees.Executer(() =>
            {
                Utilisateur utilisateur = utilisateurs.RechercherParIdentifiant(identifiant.Trim());
                if (utilisateur == null || !utilisateur.CompteActif || !RoleConnu(utilisateur.Role)
                    || !VerificateurMotDePasse.Verifier(motDePasse, utilisateur.MotDePasseHache))
                    return null;
                SessionCourante = new SessionUtilisateur(utilisateur.Id, utilisateur.Identifiant, utilisateur.Role);
                return SessionCourante;
            });
        }

        public void Deconnecter() { SessionCourante = null; }

        // Relecture du compte pour appliquer aussi une désactivation en cours de session.
        public void ExigerAcces(bool ecriture)
        {
            if (SessionCourante == null)
                throw new AccesRefuseException("Connecte-toi pour accéder aux données.");
            Utilisateur compte = AccesDonnees.Executer(() =>
                utilisateurs.RechercherParIdentifiant(SessionCourante.Identifiant));
            if (compte == null || !compte.CompteActif || !RoleConnu(compte.Role)
                || compte.Id != SessionCourante.IdUtilisateur || compte.Role != SessionCourante.Role)
            {
                Deconnecter();
                throw new AccesRefuseException("Ta session a expiré. Reconnecte-toi.");
            }
            if (ecriture && compte.Role == "consultant")
                throw new AccesRefuseException("Ton compte permet uniquement la consultation.");
        }
    }
}
