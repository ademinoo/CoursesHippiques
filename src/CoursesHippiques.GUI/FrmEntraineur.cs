using System;
using System.Drawing;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public sealed class FrmEntraineur : FrmFranceGalop
    {
        private readonly TextBox nom = new TextBox { MaxLength = 80 };
        private readonly TextBox prenom = new TextBox { MaxLength = 80 };
        private readonly TextBox localisation = new TextBox { MaxLength = 80 };
        private readonly DateTimePicker naissance = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            MaxDate = DateTime.Today,
            Value = DateTime.Today.AddYears(-30)
        };
        private readonly ComboBox civilite = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button enregistrer = ThemeFranceGalop.Bouton("Enregistrer", true);
        private readonly Button annuler = ThemeFranceGalop.Bouton("Annuler");
        private bool enregistrementEnCours;
        private int idModifie;

        public FrmEntraineur()
        {
            Titrer("Ajouter — Entraîneurs", false);
            ClientSize = new Size(520, 430);
            MaximizeBox = false;
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Nouvel entraîneur", 24, 16, 450, 32, 20, true));
            AjouterLigne("Code", new TextBox { Text = "Automatique", ReadOnly = true, TabStop = false }, 58);
            AjouterLigne("Nom", nom, 94);
            AjouterLigne("Prénom", prenom, 130);
            AjouterLigne("Naissance", naissance, 166);
            AjouterLigne("Civilité", civilite, 202);
            AjouterLigne("Localisation", localisation, 238);
            civilite.Items.AddRange(new object[] { "M", "Mme" });
            annuler.Location = new Point(240, 320);
            annuler.Size = new Size(120, 32);
            annuler.DialogResult = DialogResult.Cancel;
            enregistrer.Location = new Point(376, 320);
            enregistrer.Size = new Size(120, 32);
            Surface.Controls.Add(annuler);
            Surface.Controls.Add(enregistrer);
            AcceptButton = enregistrer;
            CancelButton = annuler;
            enregistrer.Click += Enregistrer;
        }

        public FrmEntraineur(Entraineur entraineur) : this()
        {
            if (entraineur == null)
                throw new ArgumentNullException(nameof(entraineur));
            idModifie = entraineur.Id;
            Titrer("Modifier — Entraîneurs", false);
            foreach (Control controle in Surface.Controls)
            {
                if (controle is Label && controle.Text == "Nouvel entraîneur")
                    controle.Text = "Modifier la fiche";
                foreach (Control enfant in controle.Controls)
                    if (enfant is TextBox && enfant.Text == "Automatique")
                        enfant.Text = entraineur.Id.ToString();
            }
            nom.Text = entraineur.Nom;
            prenom.Text = entraineur.Prenom;
            localisation.Text = entraineur.Localisation;
            naissance.Value = entraineur.DateNaissance;
            civilite.SelectedItem = entraineur.Civilite;
        }

        private void AjouterLigne(string titre, Control controle, int y)
        {
            Surface.Controls.Add(ThemeFranceGalop.Libelle(titre, 24, y, 150, 32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(controle, 184, y, 312, 32));
        }

        // Lit la saisie et demande son enregistrement.
        private void Enregistrer(object sender, EventArgs e)
        {
            // Evite un double enregistrement.
            if (enregistrementEnCours)
            {
                return;
            }
            if (civilite.SelectedItem == null)
            {
                DialogueFranceGalop.Informer(this,"Saisie incomplète","Choisis une civilité.",true);
                return;
            }
            // Regroupe les valeurs saisies dans un objet Entraineur.
            Entraineur entraineur = new Entraineur(idModifie,nom.Text,prenom.Text,naissance.Value,
                civilite.SelectedItem.ToString(),localisation.Text);
            enregistrementEnCours = true;
            enregistrer.Enabled = false;
            annuler.Enabled = false;
            try
            {
                // Enzo : demande l ajout a la BLL.
                if (idModifie == 0)
                {
                    int id = GestionFicheCheval.AjouterEntraineur(entraineur);
                    DialogueFranceGalop.Informer(this,"Ajout effectué","L'entraîneur a été enregistré sous le code " + id + ".");
                }
                else
                {
                    GestionFicheCheval.ModifierEntraineur(entraineur);
                }
                // Ferme la saisie et demande l actualisation de la liste.
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception erreur)
            {
                ErreursInterface.Afficher(this, erreur);
            }
            finally
            {
                enregistrementEnCours = false;
                enregistrer.Enabled = true;
                annuler.Enabled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (enregistrementEnCours && DialogResult != DialogResult.OK) e.Cancel = true;
            base.OnFormClosing(e);
        }

    }
}
