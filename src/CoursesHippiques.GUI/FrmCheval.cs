using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public sealed class FrmCheval : Form
    {
        private readonly ServicesApplication services;
        private readonly TextBox nom = Champ(80), couleur = Champ(20), pere = Champ(80), mere = Champ(80);
        private readonly DateTimePicker naissance = new DateTimePicker { Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy", Width = 370, Value = DateTime.Today.AddYears(-3), MaxDate = DateTime.Today };
        private readonly ComboBox specialite = Choix(), sexe = Choix(), proprietaire = Choix(), entraineur = Choix();
        private readonly Button enregistrer = new Button { Text = "Enregistrer", Width = 140, Height = 38 };
        private readonly Button annuler = new Button { Text = "Annuler", Width = 120, Height = 38, DialogResult = DialogResult.Cancel };
        private bool enregistrementEnCours;

        public FrmCheval(ServicesApplication services)
        {
            this.services = services;
            Text = "Ajouter un cheval"; Font = new Font("Segoe UI", 10F);
            ClientSize = new Size(660, 610); MinimumSize = new Size(630, 640);
            StartPosition = FormStartPosition.CenterParent;
            var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 12,
                Padding = new Padding(24), AutoScroll = true };
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 180));
            page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            page.Controls.Add(new Label { Text = "Nouvelle fiche cheval", AutoSize = true,
                Font = new Font("Segoe UI", 17F, FontStyle.Bold) }, 0, 0);
            page.SetColumnSpan(page.GetControlFromPosition(0, 0), 2);
            specialite.Items.AddRange(new object[] { "Plat", "Obstacle", "Trot" });
            sexe.Items.AddRange(new object[] { "Mâle", "Femelle" });
            Ligne(page, 1, "Nom", nom); Ligne(page, 2, "Date de naissance", naissance);
            Ligne(page, 3, "Couleur", couleur); Ligne(page, 4, "Spécialité", specialite);
            Ligne(page, 5, "Nom du père", pere); Ligne(page, 6, "Nom de la mère", mere);
            Ligne(page, 7, "Sexe", sexe); Ligne(page, 8, "Propriétaire", proprietaire);
            Ligne(page, 9, "Entraîneur", entraineur);
            var boutons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill };
            boutons.Controls.AddRange(new Control[] { enregistrer, annuler });
            page.Controls.Add(boutons, 1, 10);
            for (int i = 0; i < 11; i++) page.RowStyles.Add(new RowStyle(SizeType.Absolute, i == 0 ? 60 : 46));
            Controls.Add(page); AcceptButton = enregistrer; CancelButton = annuler;
            enregistrer.Click += Enregistrer;
            Shown += (s, e) => ChargerReferences();
        }

        private static TextBox Champ(int maximum) { return new TextBox { MaxLength = maximum, Width = 370 }; }
        private static ComboBox Choix() { return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 370 }; }
        private static void Ligne(TableLayoutPanel page, int ligne, string titre, Control controle)
        {
            page.Controls.Add(new Label { Text = titre, AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, 0, ligne);
            controle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            page.Controls.Add(controle, 1, ligne);
        }
        private sealed class Reference
        {
            public int Id { get; set; }
            public string Libelle { get; set; }
        }

        private void ChargerReferences()
        {
            try
            {
                services.Authentification.ExigerAcces(true);
                var proprietaires = new List<Reference>();
                foreach (var personne in services.Fiches.ListerProprietaires())
                    proprietaires.Add(new Reference { Id = personne.Id,
                        Libelle = personne.Prenom + " " + personne.Nom + " (#" + personne.Id + ")" });
                var entraineurs = new List<Reference>();
                foreach (var personne in services.Fiches.ListerEntraineurs())
                    entraineurs.Add(new Reference { Id = personne.Id,
                        Libelle = personne.Prenom + " " + personne.Nom + " (#" + personne.Id + ")" });
                proprietaire.DisplayMember = entraineur.DisplayMember = "Libelle";
                proprietaire.ValueMember = entraineur.ValueMember = "Id";
                proprietaire.DataSource = proprietaires; entraineur.DataSource = entraineurs;
                proprietaire.SelectedIndex = entraineur.SelectedIndex = -1;
                if (proprietaires.Count == 0 || entraineurs.Count == 0)
                {
                    enregistrer.Enabled = false;
                    MessageBox.Show(this, "Un propriétaire et un entraîneur doivent exister avant l'ajout d'un cheval.");
                }
            }
            catch (Exception erreur) { enregistrer.Enabled = false; ErreursInterface.Afficher(this, erreur); }
        }

        private async void Enregistrer(object sender, EventArgs e)
        {
            if (enregistrementEnCours) return;
            if (proprietaire.SelectedItem == null || entraineur.SelectedItem == null
                || sexe.SelectedItem == null || specialite.SelectedItem == null)
            { MessageBox.Show(this, "Choisis la spécialité, le sexe, le propriétaire et l'entraîneur."); return; }
            var cheval = new Cheval(0, nom.Text, naissance.Value, couleur.Text,
                specialite.SelectedItem.ToString(), pere.Text, mere.Text, sexe.SelectedItem.ToString(),
                ((Reference)proprietaire.SelectedItem).Id, ((Reference)entraineur.SelectedItem).Id);
            enregistrementEnCours = true; enregistrer.Enabled = annuler.Enabled = false;
            try
            {
                int id = await Task.Run(() => services.Fiches.AjouterCheval(cheval));
                MessageBox.Show(this, "Le cheval a été enregistré sous le code " + id + ".", "Ajout effectué");
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception erreur) { ErreursInterface.Afficher(this, erreur); }
            finally { enregistrementEnCours = false; enregistrer.Enabled = annuler.Enabled = true; }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (enregistrementEnCours && DialogResult != DialogResult.OK) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
