using System;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public sealed partial class FrmEntraineur : Form
    {
        private bool enregistrementEnCours;
        private int idModifie;

        public FrmEntraineur()
        {
            InitializeComponent();
            naissance.MaxDate = DateTime.Today;
            naissance.Value = DateTime.Today.AddYears(-30);
        }

        public FrmEntraineur(Entraineur entraineur) : this()
        {
            if (entraineur == null)
                throw new ArgumentNullException(nameof(entraineur));
            idModifie = entraineur.Id;
            Text = bandeau.Text = "Modifier — Entraîneurs";
            titreFiche.Text = "Modifier la fiche";
            code.Text = entraineur.Id.ToString();
            nom.Text = entraineur.Nom;
            prenom.Text = entraineur.Prenom;
            localisation.Text = entraineur.Localisation;
            naissance.Value = entraineur.DateNaissance;
            civilite.SelectedItem = entraineur.Civilite;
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
                    int id = GestionFicheEntraineur.AjouterEntraineur(entraineur);
                    DialogueFranceGalop.Informer(this,"Ajout effectué","L'entraîneur a été enregistré sous le code " + id + ".");
                }
                else
                {
                    GestionFicheEntraineur.ModifierEntraineur(entraineur);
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
