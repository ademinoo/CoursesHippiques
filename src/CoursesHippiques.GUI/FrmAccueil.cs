using System;
using System.Drawing;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public sealed class FrmAccueil : Form
    {
        private readonly ServicesApplication services;
        private readonly DataGridView grilleChevaux = Grille();
        private readonly DataGridView grilleEntraineurs = Grille();

        public FrmAccueil(ServicesApplication services)
        {
            this.services = services;
            Text = "Gestion des courses hippiques";
            Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(1100, 650);
            MinimumSize = new Size(850, 500);
            StartPosition = FormStartPosition.CenterParent;
            var session = services.Authentification.SessionCourante;
            var bandeau = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 65, Padding = new Padding(12), WrapContents = false };
            bandeau.Controls.Add(new Label { Text = session.Identifiant + " · " + session.Role,
                Width = 420, Height = 35, TextAlign = ContentAlignment.MiddleLeft });
            var quitter = new Button { Text = "Se déconnecter", Width = 160, Height = 35 };
            quitter.Click += (s, e) => { services.Authentification.Deconnecter(); Close(); };
            bandeau.Controls.Add(quitter);
            var onglets = new TabControl { Dock = DockStyle.Fill };
            var chevaux = new TabPage("Chevaux");
            var entraineurs = new TabPage("Entraîneurs");
            onglets.TabPages.AddRange(new[] { chevaux, entraineurs });
            bool gestion = session.Role == "gestionnaire" || session.Role == "administrateur";
            var actionsChevaux = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(8) };
            var ajouter = new Button { Text = "Ajouter un cheval", Width = 180, Height = 36, Enabled = gestion };
            ajouter.Click += AjouterCheval;
            var actualiser = new Button { Text = "Actualiser", Width = 130, Height = 36 };
            actualiser.Click += (s, e) => Actualiser();
            actionsChevaux.Controls.AddRange(new Control[] { ajouter, actualiser });
            chevaux.Controls.Add(grilleChevaux); chevaux.Controls.Add(actionsChevaux);
            var actionsEntraineurs = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(8) };
            var supprimer = new Button { Text = "Supprimer l'entraîneur", Width = 220, Height = 36, Enabled = gestion };
            supprimer.Click += SupprimerEntraineur;
            var relire = new Button { Text = "Actualiser", Width = 130, Height = 36 };
            relire.Click += (s, e) => Actualiser();
            actionsEntraineurs.Controls.AddRange(new Control[] { supprimer, relire });
            entraineurs.Controls.Add(grilleEntraineurs); entraineurs.Controls.Add(actionsEntraineurs);
            AjouterColonne(grilleChevaux, "Id", "Code"); AjouterColonne(grilleChevaux, "Nom", "Nom");
            AjouterColonne(grilleChevaux, "Age", "Âge"); AjouterColonne(grilleChevaux, "Couleur", "Couleur");
            AjouterColonne(grilleChevaux, "Specialite", "Spécialité"); AjouterColonne(grilleChevaux, "Sexe", "Sexe");
            AjouterColonne(grilleChevaux, "Proprietaire", "Propriétaire"); AjouterColonne(grilleChevaux, "Entraineur", "Entraîneur");
            AjouterColonne(grilleEntraineurs, "Id", "Code"); AjouterColonne(grilleEntraineurs, "Nom", "Nom");
            AjouterColonne(grilleEntraineurs, "Prenom", "Prénom"); AjouterColonne(grilleEntraineurs, "Civilite", "Civilité");
            AjouterColonne(grilleEntraineurs, "Localisation", "Localisation");
            Controls.Add(onglets); Controls.Add(bandeau);
            Shown += (s, e) => Actualiser();
            FormClosed += (s, e) => services.Authentification.Deconnecter();
        }

        private static DataGridView Grille()
        {
            return new DataGridView { Dock = DockStyle.Fill, ReadOnly = true, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false, BackgroundColor = Color.White };
        }
        private static void AjouterColonne(DataGridView grille, string propriete, string titre)
        { grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = propriete, HeaderText = titre, SortMode = DataGridViewColumnSortMode.NotSortable }); }

        private void TraiterErreur(Exception erreur)
        {
            ErreursInterface.Afficher(this, erreur);
            if (erreur is AccesRefuseException && services.Authentification.SessionCourante == null) Close();
        }

        private void Actualiser()
        {
            try
            {
                var chevaux = services.Fiches.ListerChevaux();
                var entraineurs = services.Fiches.ListerEntraineurs();
                grilleChevaux.DataSource = chevaux;
                grilleEntraineurs.DataSource = entraineurs;
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        private void AjouterCheval(object sender, EventArgs e)
        {
            try
            {
                services.Authentification.ExigerAcces(true);
                using (var formulaire = new FrmCheval(services))
                    if (formulaire.ShowDialog(this) == DialogResult.OK) Actualiser();
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        private void SupprimerEntraineur(object sender, EventArgs e)
        {
            var entraineur = grilleEntraineurs.CurrentRow == null ? null : grilleEntraineurs.CurrentRow.DataBoundItem as Entraineur;
            if (entraineur == null) { MessageBox.Show(this, "Sélectionne un entraîneur."); return; }
            if (MessageBox.Show(this, "Supprimer " + entraineur.Prenom + " " + entraineur.Nom + " ?",
                "Confirmer la suppression", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2) != DialogResult.Yes) return;
            try
            {
                services.Fiches.SupprimerEntraineur(entraineur.Id);
                Actualiser();
                MessageBox.Show(this, "L'entraîneur a été supprimé.", "Suppression effectuée");
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }
    }
}
