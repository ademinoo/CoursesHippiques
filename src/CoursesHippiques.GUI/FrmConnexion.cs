using System;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public partial class FrmConnexion : FrmFranceGalop
    {
        // REPERE A52 - Construit la fenêtre en appelant InitializeComponent, dans le fichier Designer.
        // Le constructeur ne vérifie pas encore un compte SQL.
        public FrmConnexion()
        {
            InitializeComponent();
        }

        // REPERE A53 - ADEM - Événement déclenché par le clic sur Se connecter.
        // Lit les TextBox, appelle la BLL, puis ouvre l’accueil si la session est valide.
        private void SeConnecter(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtIdentifiant.Text) || string.IsNullOrEmpty(txtMotDePasse.Text))
            {
                lblMessage.Text = "Renseigne l'identifiant et le mot de passe.";
                return;
            }
            btnConnexion.Enabled = false;
            try
            {
                // REPERE A54 - Appel GUI → BLL. La recherche SQL et les contrôles ne sont pas écrits dans ce bouton.
                SessionUtilisateur session = GestionUtilisateurs.Authentifier(txtIdentifiant.Text, txtMotDePasse.Text);
                txtMotDePasse.Clear();
                if (session == null)
                {
                    lblMessage.Text = "Connexion refusée. Vérifie tes informations.";
                    return;
                }
                lblMessage.Text = "";
                Hide();
                try
                {
                    // REPERE A55 - ShowDialog ouvre l’accueil en mode modal : le code attend sa fermeture.
                    // Le finally réaffiche ensuite la connexion et détruit la session, même en cas d’erreur.
                    using (FrmAccueil accueil = new FrmAccueil())
                    {
                        accueil.ShowDialog(this);
                    }
                }
                finally
                {
                    GestionUtilisateurs.Deconnecter();
                    Show();
                }
            }
            catch (Exception erreur)
            {
                txtMotDePasse.Clear();
                lblMessage.Text = "Connexion impossible.";
                ErreursInterface.Afficher(this, erreur);
            }
            finally
            {
                btnConnexion.Enabled = true;
            }
        }

        // REPERE A56 - La fermeture de cette fenêtre déclenche aussi la déconnexion.
        // base.OnFormClosed conserve le comportement habituel de Windows Forms.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            GestionUtilisateurs.Deconnecter();
            base.OnFormClosed(e);
        }
    }
}
