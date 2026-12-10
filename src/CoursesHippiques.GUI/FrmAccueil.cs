using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public sealed class FrmAccueil : FrmFranceGalop
    {
        private readonly ServicesApplication services;
        private readonly DataGridView grilleChevaux = ThemeFranceGalop.Grille();
        private readonly DataGridView grilleEntraineurs = ThemeFranceGalop.Grille();
        private readonly DataGridView grilleChevauxEntraines = ThemeFranceGalop.Grille();
        private readonly Panel contenu = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
        private readonly Panel fiche = new Panel { Size = new Size(452,430), BackColor = Color.White };
        private readonly PanneauBordure cadreListe = new PanneauBordure();
        private readonly Panel separation = new Panel { Width = 1, BackColor = ThemeFranceGalop.Bordure };
        private readonly Label titre, titreListe, compteur, selection, titreFiche, titreChevaux, indication;
        private readonly Label statut, compte;
        private readonly Dictionary<string,TextBox> champs = new Dictionary<string,TextBox>();
        private readonly List<Control> lignes = new List<Control>();
        private readonly BoutonFranceGalop navChevaux, navEntraineurs;
        private readonly Button ajouter, modifier, supprimer;
        private readonly bool gestion;
        private bool vueChevaux = true;
        private List<Cheval> chevaux = new List<Cheval>();
        private List<Entraineur> entraineurs = new List<Entraineur>();

        public FrmAccueil(ServicesApplication services)
        {
            this.services = services;
            Titrer("Chevaux"); ClientSize = new Size(1280,640); MinimumSize = new Size(1100,640);
            var session = services.Authentification.SessionCourante;
            gestion = session.Role == "gestionnaire" || session.Role == "administrateur";
            var gauche = new Panel { Dock = DockStyle.Left, Width = 200, BackColor = ThemeFranceGalop.Panneau };
            gauche.Controls.Add(ThemeFranceGalop.Libelle("France Galop",20,24,170,28,18,true));
            var legende = ThemeFranceGalop.Libelle("GESTION DES COURSES",20,51,170,18,10);
            legende.ForeColor = ThemeFranceGalop.Secondaire; gauche.Controls.Add(legende);
            navChevaux = Navigation("♞   Chevaux",96,true, () => ChangerVue(true));
            navEntraineurs = Navigation("♙   Entraîneurs",140,true, () => ChangerVue(false));
            gauche.Controls.Add(navChevaux); gauche.Controls.Add(navEntraineurs);
            gauche.Controls.Add(Navigation("▦   Courses",184,false,null));
            gauche.Controls.Add(Navigation("⇄   Engagements",228,false,null));
            gauche.Controls.Add(Navigation("☷   Résultats",272,false,null));
            var deconnexion = Navigation("↪   Déconnexion",0,true, () => { services.Authentification.Deconnecter(); Close(); });
            gauche.Controls.Add(deconnexion);
            gauche.Resize += (s,e) => deconnexion.Top = gauche.Height-67;
            var bordGauche = new Panel { Dock = DockStyle.Right, Width = 1, BackColor = ThemeFranceGalop.Bordure };
            gauche.Controls.Add(bordGauche);
            var droite = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var barreEtat = new Panel { Dock = DockStyle.Bottom, Height = 28, BackColor = ColorTranslator.FromHtml("#F7F9FB") };
            statut = ThemeFranceGalop.Libelle("Prêt",20,0,500,28,11); statut.ForeColor = ThemeFranceGalop.Secondaire;
            compte = ThemeFranceGalop.Libelle("Connecté : " + session.Identifiant,0,0,350,28,11);
            compte.ForeColor = ThemeFranceGalop.Secondaire; compte.TextAlign = ContentAlignment.MiddleRight;
            barreEtat.Controls.Add(statut); barreEtat.Controls.Add(compte);
            barreEtat.Resize += (s,e) => compte.Left = barreEtat.Width-compte.Width-20;
            droite.Controls.Add(contenu); droite.Controls.Add(barreEtat);
            Surface.Controls.Add(droite); Surface.Controls.Add(gauche);
            titre = ThemeFranceGalop.Libelle("Chevaux",20,18,600,40,28,true);
            titreListe = ThemeFranceGalop.Libelle("Liste des chevaux",20,78,350,28,16,true);
            compteur = ThemeFranceGalop.Libelle("",0,80,150,26,12); compteur.TextAlign = ContentAlignment.MiddleRight;
            compteur.ForeColor = ThemeFranceGalop.Secondaire;
            selection = ThemeFranceGalop.Libelle("",20,0,500,24,12); selection.ForeColor = ThemeFranceGalop.Secondaire;
            titreFiche = ThemeFranceGalop.Libelle("Fiche du cheval",0,0,452,28,16,true);
            fiche.Controls.Add(titreFiche);
            titreChevaux = ThemeFranceGalop.Libelle("Chevaux entraînés",0,258,452,28,16,true);
            grilleChevauxEntraines.Location = new Point(0,292); grilleChevauxEntraines.Size = new Size(452,108);
            grilleChevauxEntraines.Name = "grilleChevauxEntraines";
            ThemeFranceGalop.Colonne(grilleChevauxEntraines,"Id","N°",40);
            ThemeFranceGalop.Colonne(grilleChevauxEntraines,"Nom","Nom",170);
            ThemeFranceGalop.Colonne(grilleChevauxEntraines,"Age","Âge",50);
            ThemeFranceGalop.Colonne(grilleChevauxEntraines,"Sexe","Sexe",80);
            grilleChevauxEntraines.CellDoubleClick += OuvrirCheval;
            indication = ThemeFranceGalop.Libelle("Cliquer un cheval pour ouvrir sa fiche",0,401,452,24,11);
            indication.ForeColor = ThemeFranceGalop.Secondaire;
            fiche.Controls.Add(titreChevaux); fiche.Controls.Add(grilleChevauxEntraines); fiche.Controls.Add(indication);
            ajouter = ThemeFranceGalop.Bouton("Ajouter"); ajouter.Click += AjouterCheval;
            modifier = ThemeFranceGalop.Bouton("Modifier",true); modifier.Click += (sender, e) => { if (vueChevaux) ModifierCheval(sender, e); else ModifierEntraineur(sender, e); };
            supprimer = ThemeFranceGalop.Bouton("Supprimer"); supprimer.Click += SupprimerSelection;
            contenu.Controls.AddRange(new Control[] { titre,titreListe,compteur,cadreListe,separation,fiche,selection,ajouter,modifier,supprimer });
            grilleChevaux.Name = "grilleChevaux"; grilleEntraineurs.Name = "grilleEntraineurs";
            grilleChevaux.Dock = grilleEntraineurs.Dock = DockStyle.Fill;
            ThemeFranceGalop.Colonne(grilleChevaux,"Id","N°",44);
            ThemeFranceGalop.Colonne(grilleChevaux,"Nom","Nom",176);
            ThemeFranceGalop.Colonne(grilleChevaux,"Couleur","Couleur",126);
            ThemeFranceGalop.Colonne(grilleChevaux,"Age","Âge",62);
            ThemeFranceGalop.Colonne(grilleChevaux,"Sexe","Sexe",132);
            ThemeFranceGalop.Colonne(grilleEntraineurs,"Id","N°",44);
            ThemeFranceGalop.Colonne(grilleEntraineurs,"Nom","Nom",140);
            ThemeFranceGalop.Colonne(grilleEntraineurs,"Prenom","Prénom",130);
            ThemeFranceGalop.Colonne(grilleEntraineurs,"Localisation","Localisation",170);
            grilleChevaux.CurrentCellChanged += (s,e) => AfficherSelection();
            grilleEntraineurs.CurrentCellChanged += (s,e) => AfficherSelection();
            contenu.Resize += (s,e) => Disposer();
            Shown += (s,e) => Actualiser();
            FormClosed += (s,e) => services.Authentification.Deconnecter();
            KeyPreview = true; KeyDown += (s,e) => { if (e.KeyCode == Keys.F5) Actualiser(); };
            ChangerVue(true); Disposer();
        }

        private BoutonFranceGalop Navigation(string texte,int y,bool active,Action action)
        {
            var bouton = new BoutonFranceGalop { Text = texte, Navigation = true, Location = new Point(12,y),
                Size = new Size(176,36), Enabled = active, Font = ThemeFranceGalop.Police() };
            if (action != null) bouton.Click += (s,e) => action(); return bouton;
        }
        private void Disposer()
        {
            int largeurListe = Math.Max(360,contenu.Width-540);
            cadreListe.Bounds = new Rectangle(20,114,largeurListe,Math.Max(200,contenu.Height-210));
            compteur.Location = new Point(20+largeurListe-150,80);
            selection.Top = cadreListe.Bottom+8;
            separation.Bounds = new Rectangle(largeurListe+32,82,1,430);
            fiche.Location = new Point(largeurListe+56,78);
            int fin = contenu.Width-28;
            supprimer.Location = new Point(fin-120,contenu.Height-54);
            modifier.Location = new Point(fin-248,contenu.Height-54);
            ajouter.Location = new Point(fin-376,contenu.Height-54);
        }
        private void ChangerVue(bool cheval)
        {
            vueChevaux = cheval; Titrer(cheval ? "Chevaux" : "Entraîneurs");
            titre.Text = cheval ? "Chevaux" : "Entraîneurs";
            titreListe.Text = cheval ? "Liste des chevaux" : "Liste des entraîneurs";
            titreFiche.Text = cheval ? "Fiche du cheval" : "Fiche de l'entraîneur";
            navChevaux.Selectionne = cheval; navEntraineurs.Selectionne = !cheval;
            navChevaux.Invalidate(); navEntraineurs.Invalidate();
            ajouter.Enabled = gestion; supprimer.Enabled = gestion;
            titreChevaux.Visible = grilleChevauxEntraines.Visible = indication.Visible = !cheval;
            foreach(var ligne in lignes) { fiche.Controls.Remove(ligne); ligne.Dispose(); }
            lignes.Clear(); champs.Clear();
            string[] noms = cheval ? new[] {"Code","Nom","Couleur","Âge","Sexe","Spécialité","Nom du père","Nom de la mère","Propriétaire","Entraîneur"}
                : new[] {"Code","Nom","Prénom","Âge","Civilité","Localisation"};
            for(int i=0;i<noms.Length;i++)
            {
                var label = ThemeFranceGalop.Libelle(noms[i],0,36+i*36,135,32);
                var texte = new TextBox { ReadOnly = true, TabStop = false };
                var cadre = ThemeFranceGalop.Encadrer(texte,140,36+i*36,312,32,i==0);
                fiche.Controls.Add(label); fiche.Controls.Add(cadre); lignes.Add(label); lignes.Add(cadre); champs.Add(noms[i],texte);
            }
            cadreListe.Controls.Clear(); cadreListe.Controls.Add(cheval ? grilleChevaux : grilleEntraineurs);
            AfficherSelection();
        }
        private void AfficherSelection()
        {
            if(champs.Count==0) return;
            foreach(var champ in champs.Values) champ.Text = "";
            compteur.Text = vueChevaux ? chevaux.Count+" chevaux" : entraineurs.Count+" entraîneurs";
            selection.Text = "Aucune sélection";
            modifier.Enabled = gestion && (vueChevaux ? grilleChevaux.CurrentRow != null : grilleEntraineurs.CurrentRow != null);
            if(vueChevaux)
            {
                var cheval = grilleChevaux.CurrentRow == null ? null : grilleChevaux.CurrentRow.DataBoundItem as Cheval;
                if(cheval==null) return;
                champs["Code"].Text=cheval.Id.ToString(); champs["Nom"].Text=cheval.Nom;
                champs["Couleur"].Text=cheval.Couleur; champs["Âge"].Text=cheval.Age.ToString(); champs["Sexe"].Text=cheval.Sexe;
                champs["Spécialité"].Text=cheval.Specialite=="Plat" ? "Galop" : cheval.Specialite=="Obstacle" ? "Obstacles" : cheval.Specialite;
                champs["Nom du père"].Text=cheval.NomPere; champs["Nom de la mère"].Text=cheval.NomMere;
                champs["Propriétaire"].Text=cheval.Proprietaire; champs["Entraîneur"].Text=cheval.Entraineur;
                selection.Text="Sélection : "+cheval.Nom;
            }
            else
            {
                var entraineur = grilleEntraineurs.CurrentRow == null ? null : grilleEntraineurs.CurrentRow.DataBoundItem as Entraineur;
                if(entraineur==null) { grilleChevauxEntraines.DataSource = new List<Cheval>(); titreChevaux.Text="Chevaux entraînés (0)"; return; }
                champs["Code"].Text=entraineur.Id.ToString(); champs["Nom"].Text=entraineur.Nom; champs["Prénom"].Text=entraineur.Prenom;
                int age=DateTime.Today.Year-entraineur.DateNaissance.Year;
                if(entraineur.DateNaissance>DateTime.Today.AddYears(-age)) age--;
                champs["Âge"].Text=age.ToString(); champs["Civilité"].Text=entraineur.Civilite=="Mme" ? "Femme" : "Homme";
                champs["Localisation"].Text=entraineur.Localisation;
                var lies=chevaux.Where(c=>c.IdEntraineur==entraineur.Id).ToList();
                grilleChevauxEntraines.DataSource=lies; titreChevaux.Text="Chevaux entraînés ("+lies.Count+")";
                selection.Text="Sélection : "+entraineur.Prenom+" "+entraineur.Nom;
            }
        }
        // Relit la base pour afficher les donnees apres un ajout ou une modification.
        private void Actualiser()
        {
            try
            {
                var nouveauxChevaux=services.Fiches.ListerChevaux();
                var nouveauxEntraineurs=services.Fiches.ListerEntraineurs();
                chevaux=nouveauxChevaux; entraineurs=nouveauxEntraineurs;
                grilleChevaux.DataSource=chevaux; grilleEntraineurs.DataSource=entraineurs;
                AfficherSelection(); statut.Text="Prêt";
            }
            catch(Exception erreur) { TraiterErreur(erreur); }
        }
        private void TraiterErreur(Exception erreur)
        {
            ErreursInterface.Afficher(this,erreur);
            if(erreur is AccesRefuseException && services.Authentification.SessionCourante==null) Close();
        }
        // Le bouton Ajouter ouvre le formulaire de la vue active : cheval ou entraineur.
        private void AjouterCheval(object sender,EventArgs e)
        {
            try
            {
                services.Authentification.ExigerAcces(true);
                using(Form fenetre = vueChevaux ? (Form)new FrmCheval(services) : new FrmEntraineur(services))
                    if(fenetre.ShowDialog(this)==DialogResult.OK) Actualiser();
            }
            catch(Exception erreur) { TraiterErreur(erreur); }
        }
        // Ouvre le cheval selectionne et actualise la liste si la sauvegarde a reussi.
        private void ModifierCheval(object sender,EventArgs e)
        {
            if (!vueChevaux) return;
            var cheval = grilleChevaux.CurrentRow == null ? null : grilleChevaux.CurrentRow.DataBoundItem as Cheval;
            if (cheval == null) return;
            try
            {
                services.Authentification.ExigerAcces(true);
                using (var fenetre = new FrmCheval(services, cheval))
                    if (fenetre.ShowDialog(this) == DialogResult.OK) Actualiser();
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        private void SupprimerSelection(object sender,EventArgs e)
        {
            if(vueChevaux)
            {
                var cheval = grilleChevaux.CurrentRow == null ? null : grilleChevaux.CurrentRow.DataBoundItem as Cheval;
                if (cheval == null) { DialogueFranceGalop.Informer(this,"Suppression","Sélectionne un cheval."); return; }
                if (!DialogueFranceGalop.Confirmer(this,"Supprimer le cheval","Supprimer " + cheval.Nom + " ? Cette action est définitive.")) return;
                try { services.Fiches.SupprimerCheval(cheval.Id); Actualiser(); statut.Text = "Le cheval a été supprimé."; }
                catch (Exception erreur) { TraiterErreur(erreur); }
                return;
            }
            var entraineur=grilleEntraineurs.CurrentRow==null ? null : grilleEntraineurs.CurrentRow.DataBoundItem as Entraineur;
            if(entraineur==null) { DialogueFranceGalop.Informer(this,"Suppression","Sélectionne un entraîneur."); return; }
            if(!DialogueFranceGalop.Confirmer(this,"Supprimer l'entraîneur","Supprimer "+entraineur.Prenom+" "+entraineur.Nom+" ? Cette action est définitive.")) return;
            try { services.Fiches.SupprimerEntraineur(entraineur.Id); Actualiser(); statut.Text="L'entraîneur a été supprimé."; }
            catch(Exception erreur) { TraiterErreur(erreur); }
        }
        private void ModifierEntraineur(object sender, EventArgs e)
        {
            if (vueChevaux) return;
            var entraineur = grilleEntraineurs.CurrentRow == null ? null : grilleEntraineurs.CurrentRow.DataBoundItem as Entraineur;
            if (entraineur == null) { DialogueFranceGalop.Informer(this,"Modification","Sélectionne un entraîneur."); return; }
            try
            {
                services.Authentification.ExigerAcces(true);
                using (var fenetre = new FrmEntraineur(services, entraineur))
                    if (fenetre.ShowDialog(this) == DialogResult.OK) Actualiser();
            }
            catch (Exception erreur) { TraiterErreur(erreur); }
        }

        private void OuvrirCheval(object sender,DataGridViewCellEventArgs e)
        {
            if(e.RowIndex<0) return;
            var cheval=grilleChevauxEntraines.Rows[e.RowIndex].DataBoundItem as Cheval;
            if(cheval==null) return;
            ChangerVue(true);
            foreach(DataGridViewRow ligne in grilleChevaux.Rows)
                if(((Cheval)ligne.DataBoundItem).Id==cheval.Id) { grilleChevaux.CurrentCell=ligne.Cells[0]; break; }
        }
    }
}
