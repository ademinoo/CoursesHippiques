using System;
using System.Drawing;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public sealed class FrmEntraineur : FrmFranceGalop
    {
        private readonly ServicesApplication services;
        private readonly int id;
        private readonly TextBox nom = new TextBox { MaxLength = 80 };
        private readonly TextBox prenom = new TextBox { MaxLength = 80 };
        private readonly TextBox localisation = new TextBox { MaxLength = 80 };
        private readonly DateTimePicker naissance = new DateTimePicker {
            Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy", MaxDate = DateTime.Today };
        private readonly ComboBox civilite = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };

        public FrmEntraineur(ServicesApplication services, Entraineur entraineur)
        {
            if (services == null) throw new ArgumentNullException(nameof(services));
            if (entraineur == null) throw new ArgumentNullException(nameof(entraineur));
            this.services = services;
            id = entraineur.Id;
            Titrer("Modifier — Entraîneurs", false);
            ClientSize = new Size(520, 390); Agrandir.Visible = false;
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Modifier la fiche", 24, 16, 472, 32, 20, true));
            AjouterLigne("Code", new TextBox { ReadOnly = true, Text = id.ToString() }, 60);
            AjouterLigne("Nom", nom, 96); AjouterLigne("Prénom", prenom, 132);
            AjouterLigne("Naissance", naissance, 168); AjouterLigne("Civilité", civilite, 204);
            AjouterLigne("Localisation", localisation, 240);
            civilite.Items.AddRange(new object[] { "M", "Mme" });
            nom.Text = entraineur.Nom; prenom.Text = entraineur.Prenom;
            localisation.Text = entraineur.Localisation;
            naissance.Value = entraineur.DateNaissance; civilite.SelectedItem = entraineur.Civilite;
            var annuler = ThemeFranceGalop.Bouton("Annuler");
            annuler.Location = new Point(240, 300); annuler.DialogResult = DialogResult.Cancel;
            var enregistrer = ThemeFranceGalop.Bouton("Enregistrer", true);
            enregistrer.Location = new Point(376, 300);
            enregistrer.Click += Enregistrer;
            Surface.Controls.Add(annuler); Surface.Controls.Add(enregistrer);
            AcceptButton = enregistrer; CancelButton = annuler;
        }

        private void AjouterLigne(string titre, Control controle, int y)
        {
            Surface.Controls.Add(ThemeFranceGalop.Libelle(titre, 24, y, 150, 32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(controle, 184, y, 312, 32));
        }

        private void Enregistrer(object sender, EventArgs e)
        {
            try
            {
                services.Fiches.ModifierEntraineur(new Entraineur(id, nom.Text, prenom.Text,
                    naissance.Value.Date, civilite.SelectedItem as string, localisation.Text));
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception erreur) { ErreursInterface.Afficher(this, erreur); }
        }
    }
}
