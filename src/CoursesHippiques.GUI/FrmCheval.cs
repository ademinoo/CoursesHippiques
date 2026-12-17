using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public class FrmCheval : FrmFranceGalop
    {

        private readonly TextBox nom = Champ(80), couleur = Champ(20), pere = Champ(80), mere = Champ(80);
        private readonly DateTimePicker naissance = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Width = 370,
            Value = DateTime.Today.AddYears(-3),
            MaxDate = DateTime.Today
        };

        private readonly ComboBox specialite = Choix(), sexe = Choix(), proprietaire = Choix(), entraineur = Choix();
        private readonly Button enregistrer = ThemeFranceGalop.Bouton("Enregistrer", true);
        private readonly Button annuler = ThemeFranceGalop.Bouton("Annuler");
        private Label age;
        private Cheval chevalModifie;
        private bool enregistrementEnCours;
        private List<Reference> listeProprietaires = new List<Reference>();
        private List<Reference> listeEntraineurs = new List<Reference>();

        public FrmCheval()
        {
            Titrer("Ajouter — Chevaux", false);
            ClientSize = new Size(520, 560);
            MaximizeBox = false;
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Nouvelle fiche", 24, 16, 450, 32, 20, true));
            TextBox code = new TextBox { Text = "Automatique", ReadOnly = true, TabStop = false };
            AjouterLigne("Code", code, 58, true);
            AjouterLigne("Nom", nom, 94);
            AjouterLigne("Couleur", couleur, 130);
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Naissance / âge", 24, 166, 150, 32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(naissance, 184, 166, 214));
            age = ThemeFranceGalop.Libelle("", 410, 166, 86, 32);
            naissance.ValueChanged += Naissance_Modifiee;
            Naissance_Modifiee(this, EventArgs.Empty);
            Surface.Controls.Add(age);
            AjouterLigne("Sexe", sexe, 202);
            AjouterLigne("Spécialité", specialite, 238);
            AjouterLigne("Nom du père", pere, 274);
            AjouterLigne("Nom de la mère", mere, 310);
            AjouterLigne("Propriétaire", proprietaire, 346);
            AjouterLigne("Entraîneur", entraineur, 382);
            specialite.Items.AddRange(new object[] { "Galop", "Obstacles", "Trot" });
            sexe.Items.AddRange(new object[] { "Mâle", "Femelle" });
            Label aide = ThemeFranceGalop.Libelle("Code attribué automatiquement à l'enregistrement", 24, 430, 472, 24, 11);
            aide.ForeColor = ThemeFranceGalop.Secondaire;
            Surface.Controls.Add(aide);
            annuler.Location = new Point(240, 466);
            annuler.Size = new Size(120, 32);
            annuler.DialogResult = DialogResult.Cancel;
            enregistrer.Location = new Point(376, 466);
            enregistrer.Size = new Size(120, 32);
            Surface.Controls.Add(annuler);
            Surface.Controls.Add(enregistrer);
            AcceptButton = enregistrer;
            CancelButton = annuler;
            enregistrer.Click += Enregistrer;
            Shown += Formulaire_Affiche;
        }

        // Enzo : remplit les champs avec les valeurs du cheval choisi.
        public FrmCheval(Cheval cheval) : this()
        {
            if (cheval == null) throw new ArgumentNullException(nameof(cheval));
            chevalModifie = cheval;
            Titrer("Modifier — Chevaux",false);
            foreach (Control controle in Surface.Controls)
                if (controle is Label && controle.Text == "Nouvelle fiche") controle.Text = "Modifier la fiche";
            foreach (Control controle in Surface.Controls)
                foreach (Control enfant in controle.Controls)
                    if (enfant is TextBox && enfant.Text == "Automatique") enfant.Text = cheval.Id.ToString();
            foreach (Control controle in Surface.Controls)
                if (controle is Label && controle.Text.StartsWith("Code attribué")) controle.Text = "Le code du cheval est conservé.";
            nom.Text = cheval.Nom;
            couleur.Text = cheval.Couleur;
            pere.Text = cheval.NomPere;
            mere.Text = cheval.NomMere;
            naissance.MinDate = DateTimePicker.MinimumDateTime;
            if (cheval.DateNaissance > naissance.MaxDate) naissance.MaxDate = cheval.DateNaissance;
            naissance.Value = cheval.DateNaissance;
            sexe.SelectedItem = cheval.Sexe;
            // Retrouve la specialite du cheval dans les choix proposes.
            if (cheval.Specialite == "Plat")
            {
                specialite.SelectedItem = "Galop";
            }
            else if (cheval.Specialite == "Obstacle")
            {
                specialite.SelectedItem = "Obstacles";
            }
            else
            {
                specialite.SelectedItem = cheval.Specialite;
            }
        }

        private void AjouterLigne(string titre, Control controle, int y, bool grise = false)
        {
            Surface.Controls.Add(ThemeFranceGalop.Libelle(titre, 24, y, 150, 32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(controle, 184, y, 312, 32, grise));
        }

        private static TextBox Champ(int maximum)
        {
            return new TextBox { MaxLength = maximum, Width = 370 };
        }
        private static ComboBox Choix()
        {
            return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 370 };
        }
        private void Naissance_Modifiee(object sender, EventArgs e)
        {
            int ans = DateTime.Today.Year - naissance.Value.Year;
            if (naissance.Value.Date > DateTime.Today.AddYears(-ans))
                ans--;
            age.Text = ans + " ans";
        }

        private void Formulaire_Affiche(object sender, EventArgs e)
        {
            ChargerReferences();
        }

        private sealed class Reference
        {
            public int Id { get; set; }
            public string Libelle { get; set; }
        }

        // Charge les proprietaires et les entraineurs depuis la BLL.
        private void ChargerReferences()
        {
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                List<Reference> proprietaires = new List<Reference>();
                foreach (Proprietaire personne in GestionFicheCheval.ListerProprietaires())
                {
                    Reference choix = new Reference();
                    choix.Id = personne.Id;
                    choix.Libelle = personne.Prenom + " " + personne.Nom + " (#" + personne.Id + ")";
                    proprietaires.Add(choix);
                }
                List<Reference> entraineurs = new List<Reference>();
                foreach (Entraineur personne in GestionFicheCheval.ListerEntraineurs())
                {
                    Reference choix = new Reference();
                    choix.Id = personne.Id;
                    choix.Libelle = personne.Prenom + " " + personne.Nom + " (#" + personne.Id + ")";
                    entraineurs.Add(choix);
                }
                listeProprietaires = proprietaires;
                listeEntraineurs = entraineurs;
                proprietaire.Items.Clear();
                entraineur.Items.Clear();

                // Ajoute les noms dans le meme ordre que les listes.
                for (int i = 0; i < listeProprietaires.Count; i++)
                {
                    proprietaire.Items.Add(listeProprietaires[i].Libelle);
                }
                for (int i = 0; i < listeEntraineurs.Count; i++)
                {
                    entraineur.Items.Add(listeEntraineurs[i].Libelle);
                }

                proprietaire.SelectedIndex = -1;
                entraineur.SelectedIndex = -1;
                if (chevalModifie != null)
                {
                    // Retrouve la position des personnes du cheval dans les listes.
                    for (int i = 0; i < listeProprietaires.Count; i++)
                    {
                        if (listeProprietaires[i].Id == chevalModifie.IdProprietaire)
                        {
                            proprietaire.SelectedIndex = i;
                        }
                    }
                    for (int i = 0; i < listeEntraineurs.Count; i++)
                    {
                        if (listeEntraineurs[i].Id == chevalModifie.IdEntraineur)
                        {
                            entraineur.SelectedIndex = i;
                        }
                    }
                }
                if (proprietaires.Count == 0 || entraineurs.Count == 0)
                {
                    enregistrer.Enabled = false;
                    DialogueFranceGalop.Informer(this,"Ajout impossible","Un propriétaire et un entraîneur doivent exister avant l'ajout d'un cheval.");
                }
            }
            catch (Exception erreur) { enregistrer.Enabled = false; ErreursInterface.Afficher(this, erreur); }
        }

        // Recupere les nouvelles valeurs et demande leur enregistrement.
        private void Enregistrer(object sender, EventArgs e)
        {
            if (enregistrementEnCours)
            {
                return;
            }
            if (proprietaire.SelectedItem == null || entraineur.SelectedItem == null
                || sexe.SelectedItem == null || specialite.SelectedItem == null)
            {
                DialogueFranceGalop.Informer(this,"Saisie incomplète","Choisis la spécialité, le sexe, le propriétaire et l'entraîneur.",true);
                return;
            }
            // Garde le meme identifiant pour modifier le bon cheval.
            int codeCheval = 0;
            if (chevalModifie != null)
            {
                codeCheval = chevalModifie.Id;
            }

            // SelectedIndex donne la position du choix dans la liste.
            int positionProprietaire = proprietaire.SelectedIndex;
            int positionEntraineur = entraineur.SelectedIndex;
            int codeProprietaire = listeProprietaires[positionProprietaire].Id;
            int codeEntraineur = listeEntraineurs[positionEntraineur].Id;

            Cheval cheval = new Cheval(codeCheval, nom.Text, naissance.Value, couleur.Text,
                specialite.SelectedItem.ToString(), pere.Text, mere.Text, sexe.SelectedItem.ToString(),
                codeProprietaire, codeEntraineur);
            enregistrementEnCours = true;
            enregistrer.Enabled = false;
            annuler.Enabled = false;
            try
            {
                if (chevalModifie == null)
                {
                    int id = GestionFicheCheval.AjouterCheval(cheval);
                    DialogueFranceGalop.Informer(this,"Ajout effectué","Le cheval a été enregistré sous le code " + id + ".");
                }
                else
                {
                    // Enzo : transmet les modifications a la BLL.
                    GestionFicheCheval.ModifierCheval(cheval);
                    DialogueFranceGalop.Informer(this,"Modification effectuée","Le cheval a été modifié.");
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
