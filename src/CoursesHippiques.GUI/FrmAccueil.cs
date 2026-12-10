using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public class FrmAccueil : FrmFranceGalop
    {
        private readonly DataGridView grilleChevaux = ThemeFranceGalop.Grille();
        private readonly DataGridView grilleEntraineurs = ThemeFranceGalop.Grille();
        private readonly DataGridView grilleChevauxEntraines = ThemeFranceGalop.Grille();
        private readonly Panel contenu = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        private readonly Panel fiche = new Panel { Size = new Size(452, 430), BackColor = Color.White };
        private readonly Panel cadreListe = new Panel();
        private readonly Panel separation = new Panel { Width = 1, BackColor = ThemeFranceGalop.Bordure };
        private readonly Label titre, titreListe, compteur, selection, titreFiche, titreChevaux, indication;
        private readonly Label statut, compte;
        private readonly List<TextBox> champs = new List<TextBox>();
        private readonly List<Control> lignes = new List<Control>();
        private readonly Button navChevaux, navEntraineurs;
        private readonly Button ajouter, modifier, supprimer;
        private bool gestion;
        private Button deconnexion;
        private TextBox txtCode, txtNom, txtCouleur, txtAge, txtSexe, txtSpecialite;
        private TextBox txtPere, txtMere, txtProprietaire, txtEntraineur;
        private TextBox txtPrenom, txtCivilite, txtLocalisation;
        private bool vueChevaux = true;
        private List<Cheval> chevaux = new List<Cheval>();
        private List<Entraineur> entraineurs = new List<Entraineur>();

        // REPERE A61 - COMMUN - Construit la navigation, les grilles, la fiche et les boutons.
        // Les données SQL seront chargées à l’événement Shown, pas pendant cette construction.
        public FrmAccueil()
        {
            Titrer("Chevaux");
            ClientSize = new Size(1280, 640);
            MinimumSize = new Size(1100, 640);
            Panel gauche = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = ThemeFranceGalop.Panneau };
            gauche.Controls.Add(ThemeFranceGalop.Libelle("France Galop", 20, 24, 170, 28, 18, true));
            Label legende = ThemeFranceGalop.Libelle("GESTION DES COURSES", 20, 51, 170, 18, 10);
            legende.ForeColor = ThemeFranceGalop.Secondaire;
            gauche.Controls.Add(legende);
            navChevaux = Navigation("♞   Chevaux", 96, true, Chevaux_Click);
            navEntraineurs = Navigation("♙   Entraîneurs", 140, true, Entraineurs_Click);
            gauche.Controls.Add(navChevaux);
            gauche.Controls.Add(navEntraineurs);
            gauche.Controls.Add(Navigation("▦   Courses", 184, false, null));
            gauche.Controls.Add(Navigation("⇄   Engagements", 228, false, null));
            gauche.Controls.Add(Navigation("☷   Résultats", 272, false, null));
            deconnexion = Navigation("↪   Déconnexion", 0, true, Deconnexion_Click);
            gauche.Controls.Add(deconnexion);
            gauche.Resize += Gauche_Redimensionnee;
            Panel bordGauche = new Panel { Dock = DockStyle.Right, Width = 1, BackColor = ThemeFranceGalop.Bordure };
            gauche.Controls.Add(bordGauche);
            Panel droite = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            Panel barreEtat = new Panel { Dock = DockStyle.Bottom, Height = 28, BackColor = ColorTranslator.FromHtml("#F7F9FB") };
            statut = ThemeFranceGalop.Libelle("Prêt", 20, 0, 500, 28, 11);
            statut.ForeColor = ThemeFranceGalop.Secondaire;
            compte = ThemeFranceGalop.Libelle("", 0, 0, 350, 28, 11);
            compte.ForeColor = ThemeFranceGalop.Secondaire;
            compte.TextAlign = ContentAlignment.MiddleRight;
            barreEtat.Controls.Add(statut);
            barreEtat.Controls.Add(compte);
            barreEtat.Resize += BarreEtat_Redimensionnee;
            droite.Controls.Add(contenu);
            droite.Controls.Add(barreEtat);
            Surface.Controls.Add(droite);
            Surface.Controls.Add(gauche);
            titre = ThemeFranceGalop.Libelle("Chevaux", 20, 18, 600, 40, 28, true);
            titreListe = ThemeFranceGalop.Libelle("Liste des chevaux", 20, 78, 350, 28, 16, true);
            compteur = ThemeFranceGalop.Libelle("", 0, 80, 150, 26, 12);
            compteur.TextAlign = ContentAlignment.MiddleRight;
            compteur.ForeColor = ThemeFranceGalop.Secondaire;
            selection = ThemeFranceGalop.Libelle("", 20, 0, 500, 24, 12);
            selection.ForeColor = ThemeFranceGalop.Secondaire;
            titreFiche = ThemeFranceGalop.Libelle("Fiche du cheval", 0, 0, 452, 28, 16, true);
            fiche.Controls.Add(titreFiche);
            titreChevaux = ThemeFranceGalop.Libelle("Chevaux entraînés", 0, 258, 452, 28, 16, true);
            grilleChevauxEntraines.Location = new Point(0, 292);
            grilleChevauxEntraines.Size = new Size(452, 108);
            grilleChevauxEntraines.Name = "grilleChevauxEntraines";
            ThemeFranceGalop.Colonne(grilleChevauxEntraines, "Id", "N°", 40);
            ThemeFranceGalop.Colonne(grilleChevauxEntraines, "Nom", "Nom", 170);
            ThemeFranceGalop.Colonne(grilleChevauxEntraines, "Age", "Âge", 50);
            ThemeFranceGalop.Colonne(grilleChevauxEntraines, "Sexe", "Sexe", 80);
            grilleChevauxEntraines.CellDoubleClick += OuvrirCheval;
            indication = ThemeFranceGalop.Libelle("Cliquer un cheval pour ouvrir sa fiche", 0, 401, 452, 24, 11);
            indication.ForeColor = ThemeFranceGalop.Secondaire;
            fiche.Controls.Add(titreChevaux);
            fiche.Controls.Add(grilleChevauxEntraines);
            fiche.Controls.Add(indication);
            ajouter = ThemeFranceGalop.Bouton("Ajouter");
            ajouter.Click += AjouterCheval;
            modifier = ThemeFranceGalop.Bouton("Modifier", true);
            modifier.Click += ModifierSelection;
            supprimer = ThemeFranceGalop.Bouton("Supprimer");
            supprimer.Click += SupprimerSelection;
            contenu.Controls.AddRange(new Control[] { titre, titreListe, compteur, cadreListe, separation, fiche, selection, ajouter, modifier, supprimer });
            grilleChevaux.Name = "grilleChevaux";
            grilleEntraineurs.Name = "grilleEntraineurs";
            grilleChevaux.Dock = grilleEntraineurs.Dock = DockStyle.Fill;
            ThemeFranceGalop.Colonne(grilleChevaux, "Id", "N°", 44);
            ThemeFranceGalop.Colonne(grilleChevaux, "Nom", "Nom", 176);
            ThemeFranceGalop.Colonne(grilleChevaux, "Couleur", "Couleur", 126);
            ThemeFranceGalop.Colonne(grilleChevaux, "Age", "Âge", 62);
            ThemeFranceGalop.Colonne(grilleChevaux, "Sexe", "Sexe", 132);
            ThemeFranceGalop.Colonne(grilleEntraineurs, "Id", "N°", 44);
            ThemeFranceGalop.Colonne(grilleEntraineurs, "Nom", "Nom", 140);
            ThemeFranceGalop.Colonne(grilleEntraineurs, "Prenom", "Prénom", 130);
            ThemeFranceGalop.Colonne(grilleEntraineurs, "Localisation", "Localisation", 170);
            grilleChevaux.CurrentCellChanged += Selection_Modifiee;
            grilleEntraineurs.CurrentCellChanged += Selection_Modifiee;
            contenu.Resize += Contenu_Redimensionne;
            Shown += Accueil_Affiche;
            FormClosed += Accueil_Ferme;
            KeyPreview = true;
            KeyDown += Accueil_Touche;
            ChangerVue(true);
            Disposer();
        }

        // REPERE A62 - Fabrique un bouton du menu et lui associe une méthode de clic.
        // Ce raccourci évite de répéter les mêmes propriétés visuelles.
        private Button Navigation(string texte, int y, bool active, EventHandler action)
        {
            Button bouton = new Button
            {
                Text = texte,
                BackColor = ThemeFranceGalop.Panneau,
                FlatStyle = FlatStyle.Flat,
                Location = new Point(12, y),
                Size = new Size(176, 36),
                Enabled = active,
                Font = ThemeFranceGalop.Police()
            };
            if (action != null)
                bouton.Click += action;
            return bouton;
        }
        // REPERE A63 - Crée une ligne de fiche en lecture seule : Label, TextBox et cadre Panel.
        private TextBox AjouterChamp(string nom, int ligne)
        {
            Label label = ThemeFranceGalop.Libelle(nom, 0, 36 + ligne * 36, 135, 32);
            TextBox texte = new TextBox();
            texte.ReadOnly = true;
            texte.TabStop = false;
            Panel cadre = ThemeFranceGalop.Encadrer(texte, 140, 36 + ligne * 36, 312, 32, ligne == 0);
            fiche.Controls.Add(label);
            fiche.Controls.Add(cadre);
            lignes.Add(label);
            lignes.Add(cadre);
            champs.Add(texte);
            return texte;
        }

        private void Chevaux_Click(object sender, EventArgs e)
        {
            ChangerVue(true);
        }
        private void Entraineurs_Click(object sender, EventArgs e)
        {
            ChangerVue(false);
        }
        private void Deconnexion_Click(object sender, EventArgs e)
        {
            Close();
        }
        private void Selection_Modifiee(object sender, EventArgs e)
        {
            AfficherSelection();
        }
        private void Contenu_Redimensionne(object sender, EventArgs e)
        {
            Disposer();
        }
        private void Accueil_Ferme(object sender, FormClosedEventArgs e)
        {
            GestionUtilisateurs.Deconnecter();
        }
        private void Gauche_Redimensionnee(object sender, EventArgs e)
        {
            deconnexion.Top = ((Panel)sender).Height - 67;
        }
        private void BarreEtat_Redimensionnee(object sender, EventArgs e)
        {
            compte.Left = ((Panel)sender).Width - compte.Width - 20;
        }

        private void Accueil_Touche(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
                Actualiser();
        }

        // REPERE A64 - Lors de l’affichage réel, vérifie la session, applique les droits et charge les listes.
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

        // REPERE A65 - Ajuste les tailles et positions de la liste, de la fiche et des boutons.
        private void Disposer()
        {
            int largeurListe = Math.Max(360, contenu.Width - 540);
            cadreListe.Bounds = new Rectangle(20, 114, largeurListe, Math.Max(200, contenu.Height - 210));
            compteur.Location = new Point(20 + largeurListe - 150, 80);
            selection.Top = cadreListe.Bottom + 8;
            separation.Bounds = new Rectangle(largeurListe + 32, 82, 1, 430);
            fiche.Location = new Point(largeurListe + 56, 78);
            int fin = contenu.Width - 28;
            supprimer.Location = new Point(fin - 120, contenu.Height - 54);
            modifier.Location = new Point(fin - 248, contenu.Height - 54);
            ajouter.Location = new Point(fin - 376, contenu.Height - 54);
        }
        // REPERE A66 - Bascule entre Chevaux et Entraîneurs ; recrée les champs adaptés à la vue.
        private void ChangerVue(bool cheval)
        {
            vueChevaux = cheval;
            if (cheval)
            {
                Titrer("Chevaux");
                titre.Text = "Chevaux";
                titreListe.Text = "Liste des chevaux";
                titreFiche.Text = "Fiche du cheval";
            }
            else
            {
                Titrer("Entraîneurs");
                titre.Text = "Entraîneurs";
                titreListe.Text = "Liste des entraîneurs";
                titreFiche.Text = "Fiche de l'entraîneur";
            }
            navChevaux.BackColor = ThemeFranceGalop.Panneau;
            navEntraineurs.BackColor = ThemeFranceGalop.Panneau;
            if (cheval)
                navChevaux.BackColor = ThemeFranceGalop.Selection;
            else
                navEntraineurs.BackColor = ThemeFranceGalop.Selection;
            navChevaux.Invalidate();
            navEntraineurs.Invalidate();
            ajouter.Enabled = gestion;
            supprimer.Enabled = gestion;
            modifier.Enabled = gestion;
            titreChevaux.Visible = grilleChevauxEntraines.Visible = indication.Visible = !cheval;
            foreach (Control ligne in lignes)
            {
                fiche.Controls.Remove(ligne);
                ligne.Dispose();
            }
            lignes.Clear();
            champs.Clear();
            txtCode = AjouterChamp("Code", 0);
            txtNom = AjouterChamp("Nom", 1);
            if (cheval)
            {
                txtCouleur = AjouterChamp("Couleur", 2);
                txtAge = AjouterChamp("Âge", 3);
                txtSexe = AjouterChamp("Sexe", 4);
                txtSpecialite = AjouterChamp("Spécialité", 5);
                txtPere = AjouterChamp("Nom du père", 6);
                txtMere = AjouterChamp("Nom de la mère", 7);
                txtProprietaire = AjouterChamp("Propriétaire", 8);
                txtEntraineur = AjouterChamp("Entraîneur", 9);
            }
            else
            {
                txtPrenom = AjouterChamp("Prénom", 2);
                txtAge = AjouterChamp("Âge", 3);
                txtCivilite = AjouterChamp("Civilité", 4);
                txtLocalisation = AjouterChamp("Localisation", 5);
            }
            cadreListe.Controls.Clear();
            if (cheval)
                cadreListe.Controls.Add(grilleChevaux);
            else
                cadreListe.Controls.Add(grilleEntraineurs);
            AfficherSelection();
        }
        // REPERE A67 - Copie les propriétés de l’objet sélectionné dans les TextBox de la fiche.
        // La liste des chevaux d’un entraîneur est filtrée avec une boucle foreach.
        private void AfficherSelection()
        {
            if (champs.Count == 0)
                return;
            foreach (TextBox champ in champs)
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
                txtCode.Text = entraineur.Id.ToString();
                txtNom.Text = entraineur.Nom;
                txtPrenom.Text = entraineur.Prenom;
                int age = DateTime.Today.Year - entraineur.DateNaissance.Year;
                if (entraineur.DateNaissance > DateTime.Today.AddYears(-age))
                    age--;
                txtAge.Text = age.ToString();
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
        // REPERE A68 - Relit les listes via la BLL et les affecte à DataSource pour actualiser les grilles.
        private void Actualiser()
        {
            try
            {
                List<Cheval> nouveauxChevaux = GestionFiches.ListerChevaux();
                List<Entraineur> nouveauxEntraineurs = GestionFiches.ListerEntraineurs();
                chevaux = nouveauxChevaux;
                entraineurs = nouveauxEntraineurs;
                grilleChevaux.DataSource = chevaux;
                grilleEntraineurs.DataSource = entraineurs;
                AfficherSelection();
                statut.Text = "Prêt";
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }
        // REPERE A69 - Affiche le refus ; ferme l’accueil si la session n’est plus valide.
        private void TraiterErreur(Exception erreur)
        {
            ErreursInterface.Afficher(this, erreur);
            if (erreur is UnauthorizedAccessException && GestionUtilisateurs.SessionCourante == null)
                Close();
        }
        // REPERE A70 - PARTAGÉ - En vue Chevaux : ouvre l’ajout d’Adem.
        // En vue Entraîneurs : ouvre l’ajout d’Enzo. OK entraîne le rechargement des listes.
        private void AjouterCheval(object sender, EventArgs e)
        {
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                Form fenetre;
                if (vueChevaux)
                    fenetre = new FrmCheval();
                else
                    fenetre = new FrmEntraineur();
                using (fenetre)
                {
                    if (fenetre.ShowDialog(this) == DialogResult.OK)
                        Actualiser();
                }
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }
        private void ModifierSelection(object sender, EventArgs e)
        {
            if (vueChevaux)
                ModifierCheval(sender, e);
            else
                ModifierEntraineur(sender, e);
        }

        private void ModifierCheval(object sender, EventArgs e)
        {
            if (!vueChevaux)
                return;
            Cheval cheval = grilleChevaux.CurrentRow == null ? null : grilleChevaux.CurrentRow.DataBoundItem as Cheval;
            if (cheval == null)
                return;
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                using (FrmCheval fenetre = new FrmCheval(cheval))
                    if (fenetre.ShowDialog(this) == DialogResult.OK)
                        Actualiser();
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        // REPERE A71 - PARTAGÉ - Branche Entraîneurs : suppression d’Adem.
        // Branche Chevaux : suppression d’Axel. La confirmation seule ne suffit pas : la BLL recontrôle.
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
                    GestionFiches.SupprimerCheval(cheval.Id);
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
                GestionFiches.SupprimerEntraineur(entraineur.Id);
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

        // REPERE A72 - Un double clic sur un cheval lié bascule vers la vue Chevaux et sélectionne sa fiche.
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
