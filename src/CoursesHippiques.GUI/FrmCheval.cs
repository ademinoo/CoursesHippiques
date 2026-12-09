using System;
using System.Collections.Generic;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public sealed class FrmCheval : FrmFranceGalop
    {
        private readonly ServicesApplication services;
        private readonly TextBox nom = Champ(80), couleur = Champ(20), pere = Champ(80), mere = Champ(80);
        private readonly DateTimePicker naissance = new DateTimePicker { Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy", Width = 370, Value = DateTime.Today.AddYears(-3), MaxDate = DateTime.Today };
        private readonly ComboBox specialite = Choix(), sexe = Choix(), proprietaire = Choix(), entraineur = Choix();
        private readonly Button enregistrer = ThemeFranceGalop.Bouton("Enregistrer",true);
        private readonly Button annuler = ThemeFranceGalop.Bouton("Annuler");
        private bool enregistrementEnCours;

        public FrmCheval(ServicesApplication services)
        {
            this.services=services;
            Titrer("Ajouter — Chevaux",false); ClientSize=new Size(520,560); Agrandir.Visible=false;
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Nouvelle fiche",24,16,450,32,20,true));
            var code=new TextBox { Text="Automatique",ReadOnly=true,TabStop=false };
            AjouterLigne("Code",code,58,true);
            AjouterLigne("Nom",nom,94);
            AjouterLigne("Couleur",couleur,130);
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Naissance / âge",24,166,150,32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(naissance,184,166,214));
            var age=ThemeFranceGalop.Libelle("",410,166,86,32);
            Action actualiserAge=()=> { int ans=DateTime.Today.Year-naissance.Value.Year;
                if(naissance.Value.Date>DateTime.Today.AddYears(-ans)) ans--; age.Text=ans+" ans"; };
            naissance.ValueChanged+=(s,e)=>actualiserAge(); actualiserAge(); Surface.Controls.Add(age);
            AjouterLigne("Sexe",sexe,202);
            AjouterLigne("Spécialité",specialite,238);
            AjouterLigne("Nom du père",pere,274);
            AjouterLigne("Nom de la mère",mere,310);
            AjouterLigne("Propriétaire",proprietaire,346);
            AjouterLigne("Entraîneur",entraineur,382);
            specialite.Items.AddRange(new object[] { "Galop", "Obstacles", "Trot" });
            sexe.Items.AddRange(new object[] { "Mâle", "Femelle" });
            var aide=ThemeFranceGalop.Libelle("Code attribué automatiquement à l'enregistrement",24,430,472,24,11);
            aide.ForeColor=ThemeFranceGalop.Secondaire; Surface.Controls.Add(aide);
            annuler.Location=new Point(240,466); annuler.Size=new Size(120,32); annuler.DialogResult=DialogResult.Cancel;
            enregistrer.Location=new Point(376,466); enregistrer.Size=new Size(120,32);
            Surface.Controls.Add(annuler); Surface.Controls.Add(enregistrer);
            AcceptButton=enregistrer; CancelButton=annuler;
            enregistrer.Click+=Enregistrer; Shown+=(s,e)=>ChargerReferences();
        }

        private void AjouterLigne(string titre,Control controle,int y,bool grise=false)
        {
            Surface.Controls.Add(ThemeFranceGalop.Libelle(titre,24,y,150,32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(controle,184,y,312,32,grise));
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
                    DialogueFranceGalop.Informer(this,"Ajout impossible","Un propriétaire et un entraîneur doivent exister avant l'ajout d'un cheval.");
                }
            }
            catch (Exception erreur) { enregistrer.Enabled = false; ErreursInterface.Afficher(this, erreur); }
        }

        private async void Enregistrer(object sender, EventArgs e)
        {
            if (enregistrementEnCours) return;
            if (proprietaire.SelectedItem == null || entraineur.SelectedItem == null
                || sexe.SelectedItem == null || specialite.SelectedItem == null)
            { DialogueFranceGalop.Informer(this,"Saisie incomplète","Choisis la spécialité, le sexe, le propriétaire et l'entraîneur.",true); return; }
            var cheval = new Cheval(0, nom.Text, naissance.Value, couleur.Text,
                specialite.SelectedItem.ToString(), pere.Text, mere.Text, sexe.SelectedItem.ToString(),
                ((Reference)proprietaire.SelectedItem).Id, ((Reference)entraineur.SelectedItem).Id);
            enregistrementEnCours = true; enregistrer.Enabled = annuler.Enabled = false;
            try
            {
                int id = await Task.Run(() => services.Fiches.AjouterCheval(cheval));
                DialogueFranceGalop.Informer(this,"Ajout effectué","Le cheval a été enregistré sous le code " + id + ".");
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
