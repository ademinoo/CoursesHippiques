using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public partial class FrmCheval : Form
    {

        private Cheval chevalModifie;
        private bool enregistrementEnCours;

        public FrmCheval()
        {
            InitializeComponent();
            naissance.MaxDate = DateTime.Today;
            naissance.Value = DateTime.Today.AddYears(-3);
            Naissance_Modifiee(this, EventArgs.Empty);
        }

        // Enzo : remplit les champs avec les valeurs du cheval choisi.
        public FrmCheval(Cheval cheval) : this()
        {
            if (cheval == null) throw new ArgumentNullException(nameof(cheval));
            chevalModifie = cheval;
            Text = bandeau.Text = "Modifier — Chevaux";
            titreFiche.Text = "Modifier la fiche";
            code.Text = cheval.Id.ToString();
            aide.Text = "Le code du cheval est conservé.";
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
                foreach (Proprietaire personne in GestionFicheEntraineur.ListerProprietaires())
                {
                    Reference choix = new Reference();
                    choix.Id = personne.Id;
                    choix.Libelle = personne.Prenom + " " + personne.Nom + " (#" + personne.Id + ")";
                    proprietaires.Add(choix);
                }
                List<Reference> entraineurs = new List<Reference>();
                foreach (Entraineur personne in GestionFicheEntraineur.ListerEntraineurs())
                {
                    Reference choix = new Reference();
                    choix.Id = personne.Id;
                    choix.Libelle = personne.Prenom + " " + personne.Nom + " (#" + personne.Id + ")";
                    entraineurs.Add(choix);
                }
                // Le nom est affich?, l'identifiant reste disponible dans SelectedValue.
                proprietaire.DisplayMember = nameof(Reference.Libelle);
                proprietaire.ValueMember = nameof(Reference.Id);
                proprietaire.DataSource = proprietaires;
                entraineur.DisplayMember = nameof(Reference.Libelle);
                entraineur.ValueMember = nameof(Reference.Id);
                entraineur.DataSource = entraineurs;
                proprietaire.SelectedIndex = -1;
                entraineur.SelectedIndex = -1;
                if (chevalModifie != null)
                {
                    proprietaire.SelectedValue = chevalModifie.IdProprietaire;
                    entraineur.SelectedValue = chevalModifie.IdEntraineur;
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

            int codeProprietaire = (int)proprietaire.SelectedValue;
            int codeEntraineur = (int)entraineur.SelectedValue;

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
