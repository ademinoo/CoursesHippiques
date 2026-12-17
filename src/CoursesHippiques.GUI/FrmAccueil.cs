using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public partial class FrmAccueil : Form
    {
        private bool gestion;
        private enum Vue { Chevaux, Entraineurs, Courses }
        private Vue vue = Vue.Chevaux;
        private List<Course> courses = new List<Course>();
        private List<Cheval> chevaux = new List<Cheval>();
        private List<Entraineur> entraineurs = new List<Entraineur>();

        public FrmAccueil()
        {
            InitializeComponent();
            foreach (DataGridView grille in new[] { grilleChevaux, grilleEntraineurs, grilleChevauxEntraines, grilleCourses })
            {
                grille.AutoGenerateColumns = false;
                grille.ColumnHeadersDefaultCellStyle.BackColor = ThemeFranceGalop.Entete;
                grille.DefaultCellStyle.SelectionBackColor = ThemeFranceGalop.Selection;
                grille.DefaultCellStyle.SelectionForeColor = ThemeFranceGalop.Texte;
            }
            grilleCoursesDate.DefaultCellStyle.Format = "dd/MM/yyyy";
            ChangerVue(Vue.Chevaux);
        }

        private void Chevaux_Click(object sender, EventArgs e)
        {
            ChangerVue(Vue.Chevaux);
        }

        private void Entraineurs_Click(object sender, EventArgs e)
        {
            ChangerVue(Vue.Entraineurs);
        }

        // REPERE E05 - COURSES - Le clic active la vue intégrée puis recharge les données.
        private void Courses_Click(object sender, EventArgs e)
        {
            ChangerVue(Vue.Courses);
            Actualiser();
        }

        private void Deconnexion_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void Selection_Modifiee(object sender, EventArgs e)
        {
            AfficherSelection();
        }
        private void Accueil_Ferme(object sender, FormClosedEventArgs e)
        {
            GestionUtilisateurs.Deconnecter();
        }
        private void Accueil_Touche(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
                Actualiser();
        }

        private void Accueil_Affiche(object sender, EventArgs e)
        {
            if (DesignMode)
                return;
            try
            {
                GestionUtilisateurs.ExigerAcces(false);
                SessionUtilisateur session = GestionUtilisateurs.SessionCourante;
                gestion = session.Role == "gestionnaire" || session.Role == "administrateur";
                compte.Text = "Connecté : " + session.Identifiant;
                ChangerVue(Vue.Chevaux);
                Actualiser();
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        // REPERE C01 - COMMUN - Chaque vue associe une grille et une fiche dans le même accueil.
        private void ChangerVue(Vue nouvelleVue)
        {
            vue = nouvelleVue;
            bool cheval = vue == Vue.Chevaux;
            bool entraineur = vue == Vue.Entraineurs;
            bool course = vue == Vue.Courses;

            titre.Text = cheval ? "Chevaux" : entraineur ? "Entraîneurs" : "Courses";
            Text = bandeau.Text = "France Galop — " + titre.Text;
            titreListe.Text = "Liste des " + titre.Text.ToLowerInvariant();
            ficheCheval.Visible = grilleChevaux.Visible = cheval;
            ficheEntraineur.Visible = grilleEntraineurs.Visible = entraineur;
            ficheCourse.Visible = grilleCourses.Visible = course;
            navChevaux.BackColor = cheval ? ThemeFranceGalop.Selection : ThemeFranceGalop.Panneau;
            navEntraineurs.BackColor = entraineur ? ThemeFranceGalop.Selection : ThemeFranceGalop.Panneau;
            navCourses.BackColor = course ? ThemeFranceGalop.Selection : ThemeFranceGalop.Panneau;

            ajouter.Enabled = gestion;
            modifier.Enabled = gestion;
            supprimer.Enabled = gestion && !course;
            supprimer.Visible = !course;
            AfficherSelection();
        }

        private void AfficherSelection()
        {
            Panel fiche = ficheCheval;
            if (vue == Vue.Entraineurs)
                fiche = ficheEntraineur;
            if (vue == Vue.Courses)
                fiche = ficheCourse;
            foreach (Control cadre in fiche.Controls)
                if (cadre is Panel)
                    foreach (Control champ in cadre.Controls)
                        if (champ is TextBox)
                            champ.Text = "";
            selection.Text = "Aucune sélection";
            if (vue == Vue.Courses)
            {
                AfficherCourse();
                return;
            }
            if (vue == Vue.Chevaux)
                compteur.Text = chevaux.Count + " chevaux";
            else
                compteur.Text = entraineurs.Count + " entraîneurs";
            if (vue == Vue.Chevaux)
            {
                Cheval cheval = null;
                if (grilleChevaux.CurrentRow != null)
                {
                    cheval = (Cheval)grilleChevaux.CurrentRow.DataBoundItem;
                }
                if (cheval == null)
                    return;
                txtCode.Text = cheval.Id.ToString();
                txtNom.Text = cheval.Nom;
                txtCouleur.Text = cheval.Couleur;
                txtAge.Text = cheval.Age.ToString();
                txtSexe.Text = cheval.Sexe;
                txtSpecialite.Text = cheval.Specialite;
                if (cheval.Specialite == "Plat")
                    txtSpecialite.Text = "Galop";
                else if (cheval.Specialite == "Obstacle")
                    txtSpecialite.Text = "Obstacles";
                txtPere.Text = cheval.NomPere;
                txtMere.Text = cheval.NomMere;
                // REPERE A101 - Affiche le nom complet des deux personnes associées.
                txtProprietaire.Text = cheval.Proprietaire.NomComplet;
                txtEntraineur.Text = cheval.Entraineur.NomComplet;
                selection.Text = "Sélection : " + cheval.Nom;
            }
            else
            {
                Entraineur entraineur = null;
                if (grilleEntraineurs.CurrentRow != null)
                {
                    entraineur = (Entraineur)grilleEntraineurs.CurrentRow.DataBoundItem;
                }
                if (entraineur == null)
                {
                    grilleChevauxEntraines.DataSource = new List<Cheval>();
                    titreChevaux.Text = "Chevaux entraînés (0)";
                    return;
                }
                txtCodeEntraineur.Text = entraineur.Id.ToString();
                txtNomEntraineur.Text = entraineur.Nom;
                txtPrenom.Text = entraineur.Prenom;
                int age = DateTime.Today.Year - entraineur.DateNaissance.Year;
                if (entraineur.DateNaissance > DateTime.Today.AddYears(-age))
                    age--;
                txtAgeEntraineur.Text = age.ToString();
                txtCivilite.Text = "Homme";
                if (entraineur.Civilite == "Mme")
                    txtCivilite.Text = "Femme";
                txtLocalisation.Text = entraineur.Localisation;
                List<Cheval> lies = new List<Cheval>();
                foreach (Cheval cheval in chevaux)
                {
                    if (cheval.Entraineur.Id == entraineur.Id)
                        lies.Add(cheval);
                }
                grilleChevauxEntraines.DataSource = lies;
                titreChevaux.Text = "Chevaux entraînés (" + lies.Count + ")";
                selection.Text = "Sélection : " + entraineur.Prenom + " " + entraineur.Nom;
            }
        }

        private Course CourseSelectionnee()
        {
            if (grilleCourses.CurrentRow == null)
                return null;
            return grilleCourses.CurrentRow.DataBoundItem as Course;
        }

        // REPERE E06 - LISTE - La ligne sélectionnée fournit les conditions et les cinq allocations.
        private void AfficherCourse()
        {
            compteur.Text = courses.Count + (courses.Count == 1 ? " course" : " courses");
            Course course = CourseSelectionnee();
            modifier.Enabled = gestion && course != null && !course.ArriveeDefinitive;
            titreFicheCourse.Text = "Fiche de la course";
            if (course == null)
                return;

            if (course.ArriveeDefinitive)
                titreFicheCourse.Text += " — Arrivée définitive";
            txtCodeCourse.Text = course.Id.ToString();
            txtLibelleCourse.Text = course.Libelle;
            txtDateCourse.Text = course.DateCourse.ToString("dd/MM/yyyy");
            txtHippodrome.Text = course.Hippodrome;
            txtMaximumChevaux.Text = course.MaximumChevaux.HasValue ? course.MaximumChevaux.ToString() : "Sans limite";
            txtAgeMax.Text = course.AgeMax.HasValue ? course.AgeMax.ToString() : "Sans limite";
            txtSexeCourse.Text = course.Sexe ?? "Sans condition";
            CultureInfo francais = CultureInfo.GetCultureInfo("fr-FR");
            txtAllocation1.Text = course.Allocation1.ToString("C2", francais);
            txtAllocation2.Text = course.Allocation2.ToString("C2", francais);
            txtAllocation3.Text = course.Allocation3.ToString("C2", francais);
            txtAllocation4.Text = course.Allocation4.ToString("C2", francais);
            txtAllocation5.Text = course.Allocation5.ToString("C2", francais);
            selection.Text = "Sélection : " + course.Libelle;
        }

        // Retrouve la course par son code même si sa date a changé son ordre dans la grille.
        // REPERE A98 - MODIFICATION - Le code reste stable même si le classement par date change.
        private void SelectionnerCourse(int id)
        {
            foreach (DataGridViewRow ligne in grilleCourses.Rows)
            {
                Course course = ligne.DataBoundItem as Course;
                if (course != null && course.Id == id)
                {
                    grilleCourses.CurrentCell = ligne.Cells[0];
                    break;
                }
            }
        }

        // Recharge les listes apres un enregistrement.
        private void Actualiser(int idCourse = 0)
        {
            try
            {
                if (vue == Vue.Courses)
                {
                    Course courante = CourseSelectionnee();
                    if (idCourse == 0 && courante != null)
                        idCourse = courante.Id;
                    // REPERE E07 - LISTE - La grille reçoit les objets Course de la BLL.
                    courses = GestionFicheCourse.ListerCourses();
                    grilleCourses.DataSource = courses;
                    if (idCourse > 0)
                        SelectionnerCourse(idCourse);
                    AfficherSelection();
                    statut.Text = "Prêt";
                    return;
                }
                List<Cheval> nouveauxChevaux = GestionFicheCheval.ListerChevaux();
                List<Entraineur> nouveauxEntraineurs = GestionFicheEntraineur.ListerEntraineurs();
                chevaux = nouveauxChevaux;
                entraineurs = nouveauxEntraineurs;
                grilleChevaux.DataSource = chevaux;
                grilleEntraineurs.DataSource = entraineurs;
                AfficherSelection();
                statut.Text = "Prêt";
            }
            catch (Exception erreur)
            {
                if (vue == Vue.Courses)
                {
                    courses = new List<Course>();
                    grilleCourses.DataSource = courses;
                    AfficherSelection();
                    statut.Text = "Chargement impossible";
                }
                TraiterErreur(erreur);
            }
        }

        private void TraiterErreur(Exception erreur)
        {
            ErreursInterface.Afficher(this, erreur);
            if (erreur is UnauthorizedAccessException && GestionUtilisateurs.SessionCourante == null)
                Close();
        }
        private void AjouterSelection(object sender, EventArgs e)
        {
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                Form fenetre;
                if (vue == Vue.Chevaux)
                    fenetre = new FrmCheval();
                else if (vue == Vue.Entraineurs)
                    fenetre = new FrmEntraineur();
                else
                    // REPERE X06 - AJOUT - Le constructeur sans argument ouvre une fiche vierge.
                    fenetre = new FrmCourse();

                using (fenetre)
                {
                    if (fenetre.ShowDialog(this) == DialogResult.OK)
                    {
                        if (fenetre is FrmCourse course)
                            Actualiser(course.IdCourse);
                        else
                            Actualiser();
                    }
                }
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        private void ModifierSelection(object sender, EventArgs e)
        {
            if (vue == Vue.Chevaux)
                ModifierCheval(sender, e);
            else if (vue == Vue.Entraineurs)
                ModifierEntraineur(sender, e);
            else
                ModifierCourse();
        }

        // REPERE A95 - MODIFICATION - Transmet la course sélectionnée au formulaire de saisie.
        private void ModifierCourse()
        {
            Course course = CourseSelectionnee();
            if (course == null || course.ArriveeDefinitive)
                return;
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                using (FrmCourse fenetre = new FrmCourse(course))
                {
                    if (fenetre.ShowDialog(this) == DialogResult.OK)
                        Actualiser(course.Id);
                }
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        // Enzo : ouvre le cheval selectionne et actualise apres modification.
        private void ModifierCheval(object sender, EventArgs e)
        {
            if (vue != Vue.Chevaux)
            {
                return;
            }
            if (grilleChevaux.CurrentRow == null)
            {
                return;
            }

            // La ligne et la liste des chevaux ont le meme ordre.
            int numeroLigne = grilleChevaux.CurrentRow.Index;
            Cheval cheval = chevaux[numeroLigne];

            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                using (FrmCheval fenetre = new FrmCheval(cheval))
                {
                    if (fenetre.ShowDialog(this) == DialogResult.OK)
                    {
                        Actualiser();
                    }
                }
            }
            catch (Exception erreur)
            {
                TraiterErreur(erreur);
            }
        }

        private void SupprimerSelection(object sender, EventArgs e)
        {
            if (vue == Vue.Courses)
                return;
            if (vue == Vue.Chevaux)
            {
                Cheval cheval = null;
                if (grilleChevaux.CurrentRow != null)
                {
                    cheval = (Cheval)grilleChevaux.CurrentRow.DataBoundItem;
                }
                if (cheval == null)
                {
                    DialogueFranceGalop.Informer(this, "Suppression", "Sélectionne un cheval.");
                    return;
                }
                if (!DialogueFranceGalop.Confirmer(this, "Supprimer le cheval", "Supprimer " + cheval.Nom + " ? Cette action est définitive."))
                    return;
                try
                {
                    GestionFicheCheval.SupprimerCheval(cheval.Id);
                    Actualiser();
                    statut.Text = "Le cheval a été supprimé.";
                }
                catch (Exception erreur) { TraiterErreur(erreur); }
                return;
            }
            Entraineur entraineur = null;
            if (grilleEntraineurs.CurrentRow != null)
            {
                entraineur = (Entraineur)grilleEntraineurs.CurrentRow.DataBoundItem;
            }
            if (entraineur == null)
            {
                DialogueFranceGalop.Informer(this, "Suppression", "Sélectionne un entraîneur.");
                return;
            }
            if (!DialogueFranceGalop.Confirmer(this, "Supprimer l'entraîneur", "Supprimer " + entraineur.Prenom + " " + entraineur.Nom + " ? Cette action est définitive."))
                return;
            try
            {
                GestionFicheEntraineur.SupprimerEntraineur(entraineur.Id);
                Actualiser();
                statut.Text = "L'entraîneur a été supprimé.";
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }
        private void ModifierEntraineur(object sender, EventArgs e)
        {
            if (vue != Vue.Entraineurs)
                return;
            Entraineur entraineur = null;
            if (grilleEntraineurs.CurrentRow != null)
            {
                entraineur = (Entraineur)grilleEntraineurs.CurrentRow.DataBoundItem;
            }
            if (entraineur == null)
            {
                DialogueFranceGalop.Informer(this, "Modification", "Sélectionne un entraîneur.");
                return;
            }
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                using (FrmEntraineur fenetre = new FrmEntraineur(entraineur))
                    if (fenetre.ShowDialog(this) == DialogResult.OK)
                        Actualiser();
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        private void OuvrirCheval(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;
            Cheval cheval = grilleChevauxEntraines.Rows[e.RowIndex].DataBoundItem as Cheval;
            if (cheval == null)
                return;
            ChangerVue(Vue.Chevaux);
            foreach (DataGridViewRow ligne in grilleChevaux.Rows)
                if (((Cheval)ligne.DataBoundItem).Id == cheval.Id)
                {
                    grilleChevaux.CurrentCell = ligne.Cells[0];
                    break;
                }
        }
    }
}
