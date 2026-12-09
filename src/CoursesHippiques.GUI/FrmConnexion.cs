using System;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoursesHippiques.BLL;

namespace CoursesHippiques.GUI
{
    public partial class FrmConnexion : FrmFranceGalop
    {
        private readonly ServicesApplication services;
        private bool connexionEnCours;

        // Constructeur sans accès SQL, nécessaire au concepteur Windows Forms.
        public FrmConnexion() { InitializeComponent(); }
        public FrmConnexion(ServicesApplication services) : this() { this.services = services; }

        private async void SeConnecter(object sender, EventArgs e)
        {
            if (connexionEnCours) return;
            if (string.IsNullOrWhiteSpace(txtIdentifiant.Text) || string.IsNullOrEmpty(txtMotDePasse.Text))
            { lblMessage.Text = "Renseigne l'identifiant et le mot de passe."; return; }
            if (txtIdentifiant.Text.Trim().Length > 80)
            { lblMessage.Text = "L'identifiant est limité à 80 caractères."; return; }
            if (services == null) { lblMessage.Text = "La configuration de l'application est absente."; return; }
            connexionEnCours = true;
            btnConnexion.Enabled = false;
            txtIdentifiant.Enabled = txtMotDePasse.Enabled = false;
            lblMessage.Text = "Connexion en cours…";
            string identifiant = txtIdentifiant.Text;
            string secret = txtMotDePasse.Text;
            try
            {
                var session = await Task.Run(() => services.Authentification.Authentifier(identifiant, secret));
                secret = null;
                txtMotDePasse.Clear();
                if (session == null) { lblMessage.Text = "Connexion refusée. Vérifie tes informations."; return; }
                lblMessage.Text = "";
                Hide();
                using (var accueil = new FrmAccueil(services)) accueil.ShowDialog(this);
                services.Authentification.Deconnecter();
                Show();
                txtMotDePasse.Focus();
            }
            catch (Exception erreur)
            {
                txtMotDePasse.Clear();
                lblMessage.Text = "Connexion impossible.";
                ErreursInterface.Afficher(this, erreur);
            }
            finally
            {
                connexionEnCours = false;
                btnConnexion.Enabled = true;
                txtIdentifiant.Enabled = txtMotDePasse.Enabled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (connexionEnCours) { e.Cancel = true; return; }
            if (services != null) services.Authentification.Deconnecter();
            base.OnFormClosing(e);
        }
    }
}
