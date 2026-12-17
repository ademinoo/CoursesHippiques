using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public partial class FrmAccueil : Form
    {
        private bool gestion;
        private bool vueChevaux = true;
        private List<Cheval> chevaux = new List<Cheval>();
        private List<Entraineur> entraineurs = new List<Entraineur>();

        public FrmAccueil()
        {
            InitializeComponent();
            foreach (DataGridView grille in new[] { grilleChevaux, grilleEntraineurs, grilleChevauxEntraines })
            {
                grille.AutoGenerateColumns = false;
                grille.ColumnHeadersDefaultCellStyle.BackColor = ThemeFranceGalop.Entete;
                grille.DefaultCellStyle.SelectionBackColor = ThemeFranceGalop.Selection;
                grille.DefaultCellStyle.SelectionForeColor = ThemeFranceGalop.Texte;
            }
            ChangerVue(true);
        }

        private void Chevaux_Click(object sender, EventArgs e)
        {
            ChangerVue(true);
        }

        private void Entraineurs_Click(object sender, EventArgs e)
        {
            ChangerVue(false);
        }

        private void Courses_Click(object sender, EventArgs e)
        {
            menuCourses.Show(navCourses, navCourses.Width, 0);
        }

        // Enzo : affiche la liste des courses depuis le menu.
        private void ListeCourses_Click(object sender, EventArgs e)
        {
            using (FrmCourses fenetre = new FrmCourses())
            {
                fenetre.ShowDialog(this);
            }
        }

        private void AjoutCourse_Click(object sender, EventArgs e)
        {
            OuvrirFicheCourse(false);
        }

        private void ModificationCourse_Click(object sender, EventArgs e)
        {
            OuvrirFicheCourse(true);
        }

        private void OuvrirFicheCourse(bool modification)
        {
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                using (FrmCourse fiche = modification ? FrmCourse.ModifierParCode() : new FrmCourse())
                {
                    if (fiche.ShowDialog(this) == DialogResult.OK)
                        statut.Text = "Course n° " + fiche.IdCourse + " enregistrée.";
                }
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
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
                ChangerVue(true);
                Actualiser();
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        private void ChangerVue(bool cheval)
        {
            vueChevaux = cheval;
            titre.Text = cheval ? "Chevaux" : "Entraîneurs";
            Text = bandeau.Text = "France Galop — " + titre.Text;
            titreListe.Text = cheval ? "Liste des chevaux" : "Liste des entraîneurs";
            ficheCheval.Visible = grilleChevaux.Visible = cheval;
            ficheEntraineur.Visible = grilleEntraineurs.Visible = !cheval;
            navChevaux.BackColor = ThemeFranceGalop.Panneau;
            navEntraineurs.BackColor = ThemeFranceGalop.Panneau;
            if (cheval)
                navChevaux.BackColor = ThemeFranceGalop.Selection;
            else
                navEntraineurs.BackColor = ThemeFranceGalop.Selection;
            navChevaux.Invalidate();
            navEntraineurs.Invalidate();
            navCourses.Enabled = true;
            ajoutCourse.Enabled = gestion;
            modificationCourse.Enabled = gestion;
            ajouter.Enabled = gestion;
            supprimer.Enabled = gestion;
            modifier.Enabled = gestion;
            AfficherSelection();
        }

        private void AfficherSelection()
        {
            Panel fiche = vueChevaux ? ficheCheval : ficheEntraineur;
            foreach (Control cadre in fiche.Controls)
                if (cadre is Panel)
                    foreach (Control champ in cadre.Controls)
                        if (champ is TextBox)
                            champ.Text = "";
            if (vueChevaux)
                compteur.Text = chevaux.Count + " chevaux";
            else
                compteur.Text = entraineurs.Count + " entraîneurs";
            selection.Text = "Aucune sélection";
            if (vueChevaux)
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
                txtProprietaire.Text = cheval.Proprietaire;
                txtEntraineur.Text = cheval.Entraineur;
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
                    if (cheval.IdEntraineur == entraineur.Id)
                        lies.Add(cheval);
                }
                grilleChevauxEntraines.DataSource = lies;
                titreChevaux.Text = "Chevaux entraînés (" + lies.Count + ")";
                selection.Text = "Sélection : " + entraineur.Prenom + " " + entraineur.Nom;
            }
        }
        // Recharge les listes apres un enregistrement.
        private void Actualiser()
        {
            try
            {
                List<Cheval> nouveauxChevaux = GestionFicheCheval.ListerChevaux();
                List<Entraineur> nouveauxEntraineurs = GestionFicheEntraineur.ListerEntraineurs();
                chevaux = nouveauxChevaux;
                entraineurs = nouveauxEntraineurs;
                grilleChevaux.DataSource = chevaux;
                grilleEntraineurs.DataSource = entraineurs;
                AfficherSelection();
                statut.Text = "Prêt";
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }
        private void TraiterErreur(Exception erreur)
        {
            ErreursInterface.Afficher(this, erreur);
            if (erreur is UnauthorizedAccessException && GestionUtilisateurs.SessionCourante == null)
                Close();
        }
        // Ouvre la saisie : entraineur pour Enzo, cheval pour Adem.
        private void AjouterCheval(object sender, EventArgs e)
        {
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                Form fenetre;
                if (vueChevaux)
                {
                    fenetre = new FrmCheval();
                }
                else
                {
                    fenetre = new FrmEntraineur();
                }

                using (fenetre)
                {
                    if (fenetre.ShowDialog(this) == DialogResult.OK)
                    {
                        Actualiser();
                    }
                }
            }
            catch(Exception erreur) { TraiterErreur(erreur); }
        }
        private void ModifierSelection(object sender, EventArgs e)
        {
            if (vueChevaux)
                ModifierCheval(sender, e);
            else
                ModifierEntraineur(sender, e);
        }

        // Enzo : ouvre le cheval selectionne et actualise apres modification.
        private void ModifierCheval(object sender, EventArgs e)
        {
            if (vueChevaux == false)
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
            if (vueChevaux)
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
            if (vueChevaux)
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
            ChangerVue(true);
            foreach (DataGridViewRow ligne in grilleChevaux.Rows)
                if (((Cheval)ligne.DataBoundItem).Id == cheval.Id)
                {
                    grilleChevaux.CurrentCell = ligne.Cells[0];
                    break;
                }
        }
    }
}
