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
                IdCourse = GestionFicheCourse.AjouterCourse(course);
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
