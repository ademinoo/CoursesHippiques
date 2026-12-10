using System;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    // Ajout (lot Enzo) et modification (lot Axel) d un entraineur.
    // Cette fenetre transmet les donnees a GestionFiches, qui les controle avant le SQL.
    public sealed class FrmEntraineur : FrmFranceGalop
    {
        private readonly ServicesApplication services;
        private readonly TextBox nom = new TextBox { MaxLength = 80 };
        private readonly TextBox prenom = new TextBox { MaxLength = 80 };
        private readonly TextBox localisation = new TextBox { MaxLength = 80 };
        private readonly DateTimePicker naissance = new DateTimePicker {
            Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy",
            MaxDate = DateTime.Today, Value = DateTime.Today.AddYears(-30) };
        private readonly ComboBox civilite = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly Button enregistrer = ThemeFranceGalop.Bouton("Enregistrer", true);
        private readonly Button annuler = ThemeFranceGalop.Bouton("Annuler");
        private bool enregistrementEnCours;
        private int idModifie;

        // Construit les champs et relie le bouton Enregistrer a son action.
        public FrmEntraineur(ServicesApplication services)
        {
            this.services = services;
            Titrer("Ajouter — Entraîneurs", false);
            ClientSize = new Size(520, 430); Agrandir.Visible = false;
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Nouvel entraîneur",24,16,450,32,20,true));
            AjouterLigne("Code", new TextBox { Text = "Automatique", ReadOnly = true, TabStop = false },58);
            AjouterLigne("Nom",nom,94);
            AjouterLigne("Prénom",prenom,130);
            AjouterLigne("Naissance",naissance,166);
            AjouterLigne("Civilité",civilite,202);
            AjouterLigne("Localisation",localisation,238);
            civilite.Items.AddRange(new object[] { "M", "Mme" });
            annuler.Location = new Point(240,320); annuler.Size = new Size(120,32);
            annuler.DialogResult = DialogResult.Cancel;
            enregistrer.Location = new Point(376,320); enregistrer.Size = new Size(120,32);
            Surface.Controls.Add(annuler); Surface.Controls.Add(enregistrer);
            AcceptButton = enregistrer; CancelButton = annuler;
            enregistrer.Click += Enregistrer;
        }

        // Reutilise les champs de l ajout pour modifier une fiche existante.
        public FrmEntraineur(ServicesApplication services, Entraineur entraineur) : this(services)
        {
            if (entraineur == null) throw new ArgumentNullException(nameof(entraineur));
            idModifie = entraineur.Id;
            Titrer("Modifier — Entraîneurs", false);
            foreach (Control controle in Surface.Controls)
            {
                if (controle is Label && controle.Text == "Nouvel entraîneur") controle.Text = "Modifier la fiche";
                foreach (Control enfant in controle.Controls)
                    if (enfant is TextBox && enfant.Text == "Automatique") enfant.Text = entraineur.Id.ToString();
            }
            nom.Text = entraineur.Nom;
            prenom.Text = entraineur.Prenom;
            localisation.Text = entraineur.Localisation;
            naissance.Value = entraineur.DateNaissance;
            civilite.SelectedItem = entraineur.Civilite;
        }

        private void AjouterLigne(string titre, Control controle, int y)
        {
            Surface.Controls.Add(ThemeFranceGalop.Libelle(titre,24,y,150,32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(controle,184,y,312,32));
        }

        // Recupere la saisie et demande son enregistrement au service metier.
        private async void Enregistrer(object sender, EventArgs e)
        {
            // Evite deux enregistrements si on clique plusieurs fois.
            if (enregistrementEnCours) return;
            if (civilite.SelectedItem == null)
            {
                DialogueFranceGalop.Informer(this,"Saisie incomplète","Choisis une civilité.",true);
                return;
            }
            var entraineur = new Entraineur(idModifie,nom.Text,prenom.Text,naissance.Value,
                civilite.SelectedItem.ToString(),localisation.Text);
            enregistrementEnCours = true; enregistrer.Enabled = annuler.Enabled = false;
            try
            {
                // Attend la sauvegarde sans bloquer la fenetre.
                if (idModifie == 0)
                {
                    int id = await Task.Run(() => services.Fiches.AjouterEntraineur(entraineur));
                    DialogueFranceGalop.Informer(this,"Ajout effectué","L'entraîneur a été enregistré sous le code " + id + ".");
                }
                else
                {
                    await Task.Run(() => services.Fiches.ModifierEntraineur(entraineur));
                }
                DialogResult = DialogResult.OK; Close();
            }
            catch (Exception erreur) { ErreursInterface.Afficher(this,erreur); }
            finally { enregistrementEnCours = false; enregistrer.Enabled = annuler.Enabled = true; }
        }

        // Attend la fin de la sauvegarde avant de laisser fermer la fenetre.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (enregistrementEnCours && DialogResult != DialogResult.OK) e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
