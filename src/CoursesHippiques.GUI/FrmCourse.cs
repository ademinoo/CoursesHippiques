using System;
using System.Globalization;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public partial class FrmCourse : Form
    {
        public int IdCourse { get; private set; }
        private bool enregistrementEnCours;

        public FrmCourse()
        {
            InitializeComponent();
            sexe.SelectedIndex = 0;
            dateCourse.Value = DateTime.Today;
        }

        // La liste peut ouvrir directement la fiche de la course sélectionnée.
        public FrmCourse(Course course) : this()
        {
            if (course == null || course.Id <= 0)
                throw new ArgumentException("Sélectionne une course existante.");
            Remplir(course);
        }

        // Accès par code tant que la liste n’est pas raccordée.
        internal static FrmCourse ModifierParCode()
        {
            FrmCourse fiche = new FrmCourse();
            fiche.Text = fiche.bandeau.Text = "Modifier une course";
            fiche.titreFiche.Text = "Saisis le code de la course";
            fiche.code.Clear();
            fiche.code.ReadOnly = false;
            fiche.code.TabStop = true;
            fiche.charger.Visible = true;
            fiche.saisie.Enabled = false;
            fiche.enregistrer.Enabled = false;
            fiche.AcceptButton = fiche.charger;
            return fiche;
        }

        private void Charger(object sender, EventArgs e)
        {
            try
            {
                int id;
                if (!int.TryParse(code.Text, out id) || id <= 0)
                    throw new ArgumentException("Indique un code de course positif.");
                Remplir(GestionFicheCourse.RechercherCourse(id));
                libelle.Focus();
            }
            catch (Exception erreur)
            {
                ErreursInterface.Afficher(this, erreur);
                code.SelectAll();
                code.Focus();
            }
        }

        private void Remplir(Course course)
        {
            IdCourse = course.Id;
            Text = bandeau.Text = "Modifier une course";
            titreFiche.Text = "Modifier la fiche";
            code.Text = course.Id.ToString();
            code.ReadOnly = true;
            code.TabStop = false;
            charger.Visible = false;
            libelle.Text = course.Libelle;
            dateCourse.Value = course.DateCourse;
            hippodrome.Text = course.Hippodrome;
            maximum.Text = course.MaximumChevaux.ToString();
            ageMax.Text = course.AgeMax.ToString();
            sexe.SelectedIndex = 0;
            if (course.Sexe == "mâle") sexe.SelectedIndex = 1;
            if (course.Sexe == "femelle") sexe.SelectedIndex = 2;
            if (course.Sexe == "les deux") sexe.SelectedIndex = 3;
            CultureInfo francais = CultureInfo.GetCultureInfo("fr-FR");
            allocation1.Text = course.Allocation1.ToString("F2", francais);
            allocation2.Text = course.Allocation2.ToString("F2", francais);
            allocation3.Text = course.Allocation3.ToString("F2", francais);
            allocation4.Text = course.Allocation4.ToString("F2", francais);
            allocation5.Text = course.Allocation5.ToString("F2", francais);
            saisie.Enabled = enregistrer.Enabled = !course.ArriveeDefinitive;
            AcceptButton = enregistrer;
            if (course.ArriveeDefinitive)
            {
                Text = bandeau.Text = "Consulter une course";
                titreFiche.Text = "Arrivée définitive";
                annuler.Text = "Fermer";
                AcceptButton = annuler;
            }
        }

        private static int? LireLimite(TextBox champ, string nom)
        {
            if (string.IsNullOrWhiteSpace(champ.Text))
                return null;
            int valeur;
            if (!int.TryParse(champ.Text.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out valeur))
            {
                champ.Focus();
                throw new ArgumentException(nom + " doit être un nombre entier positif ou nul.");
            }
            return valeur;
        }

        private static decimal LireAllocation(TextBox champ, int place)
        {
            decimal montant;
            string texte = champ.Text.Trim().Replace(',', '.');
            if (!decimal.TryParse(texte, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out montant))
            {
                champ.Focus();
                throw new ArgumentException("Montant invalide pour la place " + place + ". Exemple : 1250,50.");
            }
            return montant;
        }

        private void Enregistrer(object sender, EventArgs e)
        {
            if (enregistrementEnCours || !saisie.Enabled)
                return;
            try
            {
                enregistrementEnCours = true;
                enregistrer.Enabled = annuler.Enabled = false;
                string condition = null;
                if (sexe.SelectedIndex > 0)
                    condition = sexe.SelectedItem.ToString().ToLowerInvariant();
                Course course = new Course(IdCourse, libelle.Text, dateCourse.Value, hippodrome.Text,
                    LireLimite(maximum, "Le nombre de chevaux"), LireLimite(ageMax, "L’âge maximum"),
                    condition, LireAllocation(allocation1, 1), LireAllocation(allocation2, 2),
                    LireAllocation(allocation3, 3), LireAllocation(allocation4, 4), LireAllocation(allocation5, 5));
                if (IdCourse == 0)
                    IdCourse = GestionFicheCourse.AjouterCourse(course);
                else
                    GestionFicheCourse.ModifierCourse(course);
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
                enregistrer.Enabled = annuler.Enabled = true;
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (enregistrementEnCours && DialogResult != DialogResult.OK)
                e.Cancel = true;
            base.OnFormClosing(e);
        }
    }
}
