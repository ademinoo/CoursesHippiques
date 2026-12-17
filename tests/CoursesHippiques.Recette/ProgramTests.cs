using System;
using System.Collections.Generic;
using System.Data;
using System.Configuration;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CoursesHippiques.BO;
using CoursesHippiques.BLL;
using CoursesHippiques.DAL;
using CoursesHippiques.GUI;

internal static class Program
{
    private const string Connexion = "Data Source=localhost;Initial Catalog=courses_hippiques;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=3";
    private static readonly string Prefixe = "RECETTE_ADEM_" + Guid.NewGuid().ToString("N");
    private static readonly List<string> Resultats = new List<string>();
    private static int echecs;
    private static string dossier;

    private static void Verifier(bool condition) { if (!condition) throw new Exception("Résultat inattendu"); }
    private static void Refus<T>(Action action) where T : Exception
    {
        try { action(); } catch (T) { return; }
        throw new Exception("Refus attendu : " + typeof(T).Name);
    }
    private static void Cas(string nom, Action action)
    {
        try { action(); Resultats.Add("OK | " + nom); }
        catch (Exception erreur) { echecs++; Resultats.Add("KO | " + nom + " | " + erreur.GetType().Name + " : " + erreur.Message); }
        Console.WriteLine(Resultats[Resultats.Count - 1]);
    }
    private static object Sql(string texte, params object[] valeurs)
    {
        using (var connexion = new SqlConnection(Connexion))
        using (var commande = new SqlCommand(texte, connexion))
        {
            for (int i = 0; i < valeurs.Length; i++) commande.Parameters.AddWithValue("@p" + i, valeurs[i]);
            connexion.Open();
            using (SqlDataReader lecteur = commande.ExecuteReader())
            {
                if (lecteur.Read()) return lecteur[0];
                return null;
            }
        }
    }
    private static int Effectif(string table) { return (int)Sql("SELECT COUNT(*) FROM dbo." + table); }
    private static int CreerPersonne(string table)
    {
        string complement = table == "entraineur" ? ",localisation_entraineur" : "";
        string valeur = table == "entraineur" ? ",N'Chantilly'" : "";
        return (int)Sql("INSERT dbo." + table + " (nom_" + table + ",prenom_" + table + ",date_nais_" + table +
            ",civilite_" + table + complement + ") OUTPUT INSERTED.id_" + table + " VALUES(@p0,N'Léa','1985-05-12',N'Mme'" + valeur + ")", Prefixe);
    }
    // Personnes de test pour simuler aussi les codes absents de la base.
    private static Proprietaire ProprietaireTest(int id)
    {
        return new Proprietaire(id, Prefixe, "Léa", new DateTime(1985, 5, 12), "Mme");
    }

    private static Entraineur EntraineurTest(int id)
    {
        return new Entraineur(id, Prefixe, "Léa", new DateTime(1985, 5, 12), "Mme", "Chantilly");
    }

    private static Cheval Cheval(int proprietaire, int entraineur, string nom = null, string couleur = "Bai",
        string specialite = "Galop", string sexe = "Femelle", DateTime? date = null, string pere = "Père d'Été", string mere = "Mère d'Hiver")
    {
        return new Cheval(0, nom ?? Prefixe + " d'Été", date ?? new DateTime(2022, 3, 14), couleur,
            specialite, pere, mere, sexe, ProprietaireTest(proprietaire), EntraineurTest(entraineur));
    }
    private static void Capture(Form fenetre, string fichier)
    {
        using (fenetre)
        {
            fenetre.Show(); Application.DoEvents();
            using (var image = new Bitmap(fenetre.Width, fenetre.Height))
            { fenetre.DrawToBitmap(image, new Rectangle(0, 0, image.Width, image.Height)); image.Save(Path.Combine(dossier, fichier)); }
            fenetre.Close();
        }
    }

    private static void Attendre(Func<bool> termine)
    {
        DateTime limite = DateTime.UtcNow.AddSeconds(15);
        while (!termine() && DateTime.UtcNow < limite)
        { Application.DoEvents(); System.Threading.Thread.Sleep(10); }
        Verifier(termine());
    }

    private static T Champ<T>(Form fenetre, string nom) where T : class
    {
        return fenetre.GetType().GetField(nom, System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic).GetValue(fenetre) as T;
    }

    private static void SauvegarderInterface(Form fenetre)
    {
        using (var horloge = new System.Windows.Forms.Timer { Interval = 100 })
        {
            horloge.Tick += (s,e) =>
            {
                var dialogue = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType().Name == "DialogueFranceGalop");
                if (dialogue != null) ((Button)dialogue.AcceptButton).PerformClick();
            };
            horloge.Start();
            ((Button)fenetre.AcceptButton).PerformClick();
            horloge.Stop();
            Verifier(fenetre.DialogResult == DialogResult.OK);
        }
    }

    // REPERE C06 - RECETTE - Vérifie les écritures et les refus sur des courses temporaires.
    private static void TesterCourses()
    {
        DateTime date = DateTime.Today.AddYears(1);
        Cas("Course : ajout, relecture et modification du même code", () =>
        {
            int id = GestionFicheCourse.AjouterCourse(new Course(0, " " + Prefixe + " ", date,
                " Saint-Cloud ", null, null, null, 123.45m, 100, 50, 20, 0));
            try
            {
                Course ajout = GestionFicheCourse.RechercherCourse(id);
                Verifier(ajout.Libelle == Prefixe && ajout.Hippodrome == "Saint-Cloud" &&
                    ajout.DateCourse == date && ajout.MaximumChevaux == null && ajout.AgeMax == null &&
                    ajout.Sexe == null && ajout.Allocation1 == 123.45m && !ajout.ArriveeDefinitive);
                GestionFicheCourse.ModifierCourse(new Course(id, Prefixe + " d’Été", date.AddDays(1),
                    "Auteuil", 20, 7, "femelle", 500.25m, 300, 150, 100, 50.01m));
                Course modifiee = GestionFicheCourse.RechercherCourse(id);
                Verifier(modifiee.Id == id && modifiee.Libelle == Prefixe + " d’Été" &&
                    modifiee.Hippodrome == "Auteuil" && modifiee.DateCourse == date.AddDays(1) &&
                    modifiee.MaximumChevaux == 20 && modifiee.AgeMax == 7 && modifiee.Sexe == "femelle" &&
                    modifiee.Allocation1 == 500.25m && modifiee.Allocation2 == 300 &&
                    modifiee.Allocation3 == 150 && modifiee.Allocation4 == 100 && modifiee.Allocation5 == 50.01m);
            }
            finally { Sql("DELETE dbo.course WHERE id_course=@p0", id); }
        });
        Cas("Course : saisies incorrectes refusées avant écriture", () =>
        {
            foreach (Course invalide in new[] {
                new Course(0," ",date,"Paris",1,1,null,0,0,0,0,0),
                new Course(0,Prefixe,date," ",1,1,null,0,0,0,0,0),
                new Course(0,Prefixe,date,"Paris",1000,1,null,0,0,0,0,0),
                new Course(0,Prefixe,date,"Paris",1,-1,null,0,0,0,0,0),
                new Course(0,Prefixe,date,"Paris",1,1,"autre",0,0,0,0,0),
                new Course(0,Prefixe,date,"Paris",1,1,null,-1,0,0,0,0),
                new Course(0,Prefixe,date,"Paris",1,1,null,0,0,0,0,0.001m),
                new Course(0,Prefixe,date,"Paris",1,1,null,0,0,10000000000m,0,0) })
                Refus<ArgumentException>(() => GestionFicheCourse.AjouterCourse(invalide));
            Refus<ArgumentException>(() => GestionFicheCourse.RechercherCourse(int.MaxValue));
            Refus<ArgumentException>(() => GestionFicheCourse.ModifierCourse(
                new Course(int.MaxValue,Prefixe,date,"Paris",1,1,null,0,0,0,0,0)));
        });
        Cas("Course : protection des engagements et des résultats définitifs", () =>
        {
            int id = GestionFicheCourse.AjouterCourse(new Course(0, Prefixe, date, "Chantilly",
                null, null, null, 100, 0, 0, 0, 0));
            try
            {
                Sql(@"INSERT dbo.engagement (id_course,id_cheval,id_jockey)
                    SELECT TOP 1 @p0,c.id_cheval,j.id_jockey FROM dbo.cheval c CROSS JOIN dbo.jockey j
                    WHERE c.date_nais_cheval < DATEADD(year,-1,@p1)", id, date);
                Course original = GestionFicheCourse.RechercherCourse(id);
                GestionFicheCourse.ModifierCourse(original);
                Refus<ArgumentException>(() => GestionFicheCourse.ModifierCourse(
                    new Course(id,Prefixe,date,"Paris",0,null,null,0,0,0,0,0)));
                Refus<ArgumentException>(() => GestionFicheCourse.ModifierCourse(
                    new Course(id,Prefixe,date,"Paris",null,0,null,0,0,0,0,0)));
                Sql("UPDATE dbo.course SET arrivee_definitive=1 WHERE id_course=@p0", id);
                Refus<ArgumentException>(() => GestionFicheCourse.ModifierCourse(original));
                Verifier(GestionFicheCourse.RechercherCourse(id).Hippodrome == "Chantilly");
            }
            finally
            {
                Sql("DELETE dbo.engagement WHERE id_course=@p0", id);
                Sql("DELETE dbo.course WHERE id_course=@p0", id);
            }
        });
    }

    // Pilote la fenêtre modale ouverte par le vrai bouton de l’accueil.
    private static void CliquerFicheCourse(Button bouton, Action<FrmCourse> action)
    {
        Verifier(bouton.Visible && bouton.Enabled);
        Exception erreur = null;
        bool ouverte = false;
        using (var horloge = new System.Windows.Forms.Timer { Interval = 100 })
        {
            horloge.Tick += (s, e) =>
            {
                horloge.Stop();
                var fiche = Application.OpenForms.OfType<FrmCourse>().SingleOrDefault();
                if (fiche == null) return;
                ouverte = true;
                try { action(fiche); }
                catch (Exception ex) { erreur = ex; }
                finally { if (fiche.Visible) fiche.Close(); }
            };
            horloge.Start();
            bouton.PerformClick();
        }
        if (erreur != null) throw erreur;
        Verifier(ouverte);
    }

    // REPERE C07 - RECETTE - Pilote la sélection et les boutons de l’accueil.
    private static void TesterFicheCourse()
    {
        GestionUtilisateurs.Authentifier("gestionnaire1", "PpeDemo2026!");
        int id = 0;
        try
        {
            using (var accueil = new FrmAccueil())
            {
                accueil.Show(); Application.DoEvents();
                var bouton = Champ<Button>(accueil, "navCourses");
                var grille = Champ<DataGridView>(accueil, "grilleCourses");
                var modifier = Champ<Button>(accueil, "modifier");
                var ajouter = Champ<Button>(accueil, "ajouter");
                var supprimer = Champ<Button>(accueil, "supprimer");
                var code = Champ<TextBox>(accueil, "txtCodeCourse");
                bouton.PerformClick();
                Verifier(grille.Visible && grille.ReadOnly && grille.Rows.Count == Effectif("course"));
                Verifier(!supprimer.Visible && Champ<Panel>(accueil, "ficheCourse").Visible);
                foreach (DataGridViewRow ligne in grille.Rows)
                {
                    var course = (Course)ligne.DataBoundItem;
                    grille.CurrentCell = ligne.Cells[0];
                    Verifier(code.Text == course.Id.ToString() && modifier.Enabled == !course.ArriveeDefinitive);
                    if (!course.ArriveeDefinitive) break;
                }
                using (var image = new Bitmap(accueil.Width, accueil.Height))
                {
                    accueil.DrawToBitmap(image, new Rectangle(0, 0, image.Width, image.Height));
                    image.Save(Path.Combine(dossier, "accueil-courses.png"));
                }
                CliquerFicheCourse(ajouter, fiche =>
                {
                    Champ<TextBox>(fiche, "libelle").Text = Prefixe;
                    Champ<TextBox>(fiche, "hippodrome").Text = "Deauville";
                    Champ<TextBox>(fiche, "allocation1").Text = "1500,25";
                    Champ<TextBox>(fiche, "allocation2").Text = "500.05";
                    Champ<ComboBox>(fiche, "sexe").SelectedIndex = 3;
                    SauvegarderInterface(fiche);
                    id = fiche.IdCourse;
                });
                Verifier(id > 0 && code.Text == id.ToString());
                Course ajout = GestionFicheCourse.RechercherCourse(id);
                Verifier(ajout.Allocation1 == 1500.25m && ajout.Allocation2 == 500.05m && ajout.Sexe == "les deux");
                CliquerFicheCourse(modifier, fiche =>
                {
                    Verifier(fiche.IdCourse == id && Champ<TextBox>(fiche, "code").ReadOnly);
                    Verifier(Champ<TextBox>(fiche, "libelle").Text == Prefixe);
                    Champ<TextBox>(fiche, "libelle").Text = "Annulation";
                    ((Button)fiche.CancelButton).PerformClick();
                });
                Verifier(GestionFicheCourse.RechercherCourse(id).Libelle == Prefixe);
                CliquerFicheCourse(modifier, fiche =>
                {
                    Verifier(Champ<TextBox>(fiche, "allocation1").Text == "1500,25");
                    Champ<TextBox>(fiche, "libelle").Text = "Prix de la Côte Fleurie";
                    Champ<TextBox>(fiche, "ageMax").Text = "6";
                    Champ<DateTimePicker>(fiche, "dateCourse").Value = DateTime.Today.AddYears(2);
                    using (var image = new Bitmap(fiche.Width, fiche.Height))
                    {
                        fiche.DrawToBitmap(image, new Rectangle(0, 0, image.Width, image.Height));
                        image.Save(Path.Combine(dossier, "modification-course.png"));
                    }
                    SauvegarderInterface(fiche);
                });
                Course relue = GestionFicheCourse.RechercherCourse(id);
                Verifier(relue.AgeMax == 6 && relue.Libelle == "Prix de la Côte Fleurie" && relue.Sexe == "les deux");
                Verifier(code.Text == id.ToString() && Champ<TextBox>(accueil, "txtLibelleCourse").Text == relue.Libelle);
                Champ<Button>(accueil, "navEntraineurs").PerformClick();
                Verifier(!grille.Visible && supprimer.Visible && Champ<Panel>(accueil, "ficheEntraineur").Visible);
                accueil.Close();
            }
        }
        finally
        {
            if (id > 0) Sql("DELETE dbo.course WHERE id_course=@p0", id);
            GestionUtilisateurs.Deconnecter();
        }
    }

    // REPERE C08 - RECETTE - Vérifie la consultation sans droit d’écriture.
    private static void TesterConsultantCourses()
    {
        GestionUtilisateurs.Authentifier("consultant1", "PpeDemo2026!");
        using (var accueil = new FrmAccueil())
        {
            accueil.Show(); Application.DoEvents();
            Champ<Button>(accueil, "navCourses").PerformClick();
            Verifier(Champ<DataGridView>(accueil, "grilleCourses").Visible);
            Verifier(!Champ<Button>(accueil, "ajouter").Enabled && !Champ<Button>(accueil, "modifier").Enabled);
            Verifier(!Champ<Button>(accueil, "supprimer").Visible);
            accueil.Close();
        }
    }

    private static int TesterInterface()
    {
        GestionUtilisateurs.SetchaineConnexion(new ConnectionStringSettings("CoursesHippiques", Connexion));
        Cas("Interface : champs vides signalés sans connexion", () =>
        {
            using (var fenetre = new FrmConnexion())
            {
                fenetre.Show(); Application.DoEvents();
                ((Button)fenetre.Controls.Find("btnConnexion", true).Single()).PerformClick();
                Verifier(fenetre.Controls.Find("lblMessage", true).Single().Text.Contains("Renseigne"));
                Verifier(GestionUtilisateurs.SessionCourante == null);
                fenetre.Close();
            }
        });
        Cas("Interface : connexion refusée et mot de passe effacé", () =>
        {
            using (var fenetre = new FrmConnexion())
            {
                fenetre.Show(); Application.DoEvents();
                var secret = (TextBox)fenetre.Controls.Find("txtMotDePasse", true).Single();
                var bouton = (Button)fenetre.Controls.Find("btnConnexion", true).Single();
                fenetre.Controls.Find("txtIdentifiant", true).Single().Text = "admin";
                secret.Text = "incorrect"; bouton.PerformClick();
                Attendre(() => bouton.Enabled);
                Verifier(secret.Text == "" && GestionUtilisateurs.SessionCourante == null);
                Verifier(fenetre.Controls.Find("lblMessage", true).Single().Text.Contains("refusée"));
                fenetre.Close();
            }
        });
        Cas("Interface : connexion par bouton, accueil, fermeture et session détruite", () =>
        {
            using (var fenetre = new FrmConnexion())
            using (var horloge = new System.Windows.Forms.Timer { Interval = 100 })
            {
                bool menuVu = false;
                horloge.Tick += (s, e) =>
                {
                    var accueil = Application.OpenForms.Cast<Form>().OfType<FrmAccueil>().FirstOrDefault();
                    if (accueil != null) { menuVu = true; accueil.Close(); }
                };
                fenetre.Show(); Application.DoEvents();
                fenetre.Controls.Find("txtIdentifiant", true).Single().Text = "gestionnaire1";
                fenetre.Controls.Find("txtMotDePasse", true).Single().Text = "PpeDemo2026!";
                var bouton = (Button)fenetre.Controls.Find("btnConnexion", true).Single();
                horloge.Start(); bouton.PerformClick();
                Attendre(() => menuVu && bouton.Enabled);
                horloge.Stop();
                Verifier(fenetre.Visible && GestionUtilisateurs.SessionCourante == null);
                fenetre.Close();
            }
        });
        Cas("Interface : références chargées, sélections obligatoires et annulation sans insertion", () =>
        {
            GestionUtilisateurs.Authentifier("gestionnaire1", "PpeDemo2026!");
            int avant = Effectif("cheval");
            using (var fenetre = new FrmCheval())
            {
                fenetre.Show(); Application.DoEvents();
                var proprietaires = Champ<ComboBox>(fenetre, "proprietaire");
                var entraineurs = Champ<ComboBox>(fenetre, "entraineur");
                Verifier(proprietaires.Items.Count == Effectif("proprietaire") && entraineurs.Items.Count == Effectif("entraineur"));
                Verifier(proprietaires.SelectedIndex == -1 && entraineurs.SelectedIndex == -1);
                Champ<TextBox>(fenetre, "nom").Text = "ANNULATION_RECETTE";
                Champ<Button>(fenetre, "annuler").PerformClick(); fenetre.Close();
            }
            Verifier(Effectif("cheval") == avant);
            GestionUtilisateurs.Deconnecter();
        });
        Cas("Maquette : fiche entraîneur, chevaux liés et double clic vers la fiche cheval", () =>
        {
            GestionUtilisateurs.Authentifier("gestionnaire1","PpeDemo2026!");
            using(var fenetre = new FrmAccueil())
            {
                fenetre.Show(); Application.DoEvents();
                var type=typeof(FrmAccueil);
                var flags=System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                ((Button)type.GetField("navEntraineurs",flags).GetValue(fenetre)).PerformClick();
                var grille=(DataGridView)type.GetField("grilleEntraineurs",flags).GetValue(fenetre);
                foreach(DataGridViewRow ligne in grille.Rows)
                    if(((Entraineur)ligne.DataBoundItem).Id==1) grille.CurrentCell=ligne.Cells[0];
                var lies=(DataGridView)type.GetField("grilleChevauxEntraines",flags).GetValue(fenetre);
                Verifier(lies.Rows.Count==4);
                int attendu=((Cheval)lies.Rows[0].DataBoundItem).Id;
                type.GetMethod("OuvrirCheval",flags).Invoke(fenetre,new object[] {lies,new DataGridViewCellEventArgs(0,0)});
                var chevaux=(DataGridView)type.GetField("grilleChevaux",flags).GetValue(fenetre);
                Verifier(((Cheval)chevaux.CurrentRow.DataBoundItem).Id==attendu);
                fenetre.Close();
            }
        });
        Cas("Maquette : confirmation avec annulation par défaut", () =>
        {
            var type=typeof(FrmAccueil).Assembly.GetType("CoursesHippiques.GUI.DialogueFranceGalop");
            using(var dialogue=(Form)Activator.CreateInstance(type,System.Reflection.BindingFlags.Instance |
                System.Reflection.BindingFlags.NonPublic,null,new object[] {"Supprimer l'entraîneur","Supprimer la fiche ? Cette action est définitive.",true,false},null))
            {
                dialogue.Show(); Application.DoEvents();
                var annuler=dialogue.AcceptButton as Button;
                Verifier(annuler!=null && annuler.Text=="Annuler" && dialogue.CancelButton==annuler);
                using(var image=new Bitmap(dialogue.Width,dialogue.Height))
                { dialogue.DrawToBitmap(image,new Rectangle(0,0,image.Width,image.Height)); image.Save(Path.Combine(dossier,"confirmation.png")); }
                annuler.PerformClick(); Verifier(dialogue.DialogResult==DialogResult.Cancel); dialogue.Close();
            }
        });
        Cas("Axel interface : prechargement, annulation et sauvegarde entraineur", () =>
        {
            int id = CreerPersonne("entraineur");
            try
            {
                GestionUtilisateurs.Authentifier("gestionnaire1", "PpeDemo2026!");
                var original = GestionFicheEntraineur.ListerEntraineurs().Single(x => x.Id == id);
                var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                using (var fenetre = new FrmEntraineur(original))
                {
                    fenetre.Show(); Application.DoEvents();
                    var nom = (TextBox)typeof(FrmEntraineur).GetField("nom", flags).GetValue(fenetre);
                    using (var image = new Bitmap(fenetre.Width, fenetre.Height))
                    { fenetre.DrawToBitmap(image, new Rectangle(0,0,image.Width,image.Height)); image.Save(Path.Combine(dossier,"modification-entraineur.png")); }
                    Verifier(nom.Text == Prefixe);
                    nom.Text = "Ne pas enregistrer";
                    ((Button)fenetre.CancelButton).PerformClick(); fenetre.Close();
                }
                Verifier(GestionFicheEntraineur.ListerEntraineurs().Single(x => x.Id == id).Nom == Prefixe);
                using (var fenetre = new FrmEntraineur(original))
                {
                    fenetre.Show(); Application.DoEvents();
                    ((TextBox)typeof(FrmEntraineur).GetField("localisation", flags).GetValue(fenetre)).Text = "Deauville";
                    ((Button)fenetre.AcceptButton).PerformClick();
                    Verifier(fenetre.DialogResult == DialogResult.OK);
                }
                Verifier(GestionFicheEntraineur.ListerEntraineurs().Single(x => x.Id == id).Localisation == "Deauville");
            }
            finally { Sql("DELETE dbo.entraineur WHERE id_entraineur=@p0", id); GestionUtilisateurs.Deconnecter(); }
        });
        Cas("Axel interface : annulation puis confirmation suppression cheval", () =>
        {
            GestionUtilisateurs.Authentifier("gestionnaire1", "PpeDemo2026!");
            var personnes = GestionFicheEntraineur.ListerProprietaires();
            var entraineurs = GestionFicheEntraineur.ListerEntraineurs();
            int id = GestionFicheCheval.AjouterCheval(Cheval(personnes[0].Id, entraineurs[0].Id, Prefixe + " UI"));
            try
            {
                using (var fenetre = new FrmAccueil())
                {
                    fenetre.Show(); Application.DoEvents();
                    var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                    var grille = (DataGridView)typeof(FrmAccueil).GetField("grilleChevaux", flags).GetValue(fenetre);
                    foreach (DataGridViewRow ligne in grille.Rows)
                        if (((Cheval)ligne.DataBoundItem).Id == id) grille.CurrentCell = ligne.Cells[0];
                    var bouton = (Button)typeof(FrmAccueil).GetField("supprimer", flags).GetValue(fenetre);
                    foreach (bool confirmer in new[] { false, true })
                    using (var horloge = new System.Windows.Forms.Timer { Interval = 100 })
                    {
                        horloge.Tick += (s,e) =>
                        {
                            var dialogue = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType().Name == "DialogueFranceGalop");
                            if (dialogue == null) return;
                            horloge.Stop();
                            var boutons = dialogue.Controls.Cast<Control>().SelectMany(c => c.Controls.Cast<Control>()).OfType<Button>();
                            boutons.Single(b => b.Text == (confirmer ? "Confirmer" : "Annuler")).PerformClick();
                        };
                        horloge.Start(); bouton.PerformClick(); horloge.Stop();
                        Verifier((int)Sql("SELECT COUNT(*) FROM dbo.cheval WHERE id_cheval=@p0",id) == (confirmer ? 0 : 1));
                    }
                    fenetre.Close();
                }
            }
            finally { Sql("DELETE dbo.cheval WHERE id_cheval=@p0",id); GestionUtilisateurs.Deconnecter(); }
        });
        Cas("Enzo interface : ajout entraineur, annulation puis persistance", () =>
        {
            GestionUtilisateurs.Authentifier("gestionnaire1", "PpeDemo2026!");
            int avant = Effectif("entraineur");
            try
            {
                using (var fenetre = new FrmEntraineur())
                {
                    fenetre.Show(); Application.DoEvents();
                    Champ<TextBox>(fenetre,"nom").Text = Prefixe;
                    ((Button)fenetre.CancelButton).PerformClick(); fenetre.Close();
                }
                Verifier(Effectif("entraineur") == avant);
                using (var fenetre = new FrmEntraineur())
                {
                    fenetre.Show(); Application.DoEvents();
                    Champ<TextBox>(fenetre,"nom").Text = Prefixe;
                    Champ<TextBox>(fenetre,"prenom").Text = "Enzo";
                    Champ<TextBox>(fenetre,"localisation").Text = "Chantilly";
                    Champ<ComboBox>(fenetre,"civilite").SelectedItem = "M";
                    SauvegarderInterface(fenetre);
                }
                Verifier(Effectif("entraineur") == avant + 1);
                Verifier(GestionFicheEntraineur.ListerEntraineurs().Single(x => x.Nom == Prefixe).Prenom == "Enzo");
            }
            finally { Sql("DELETE dbo.entraineur WHERE nom_entraineur=@p0",Prefixe); GestionUtilisateurs.Deconnecter(); }
        });
        Cas("Enzo interface : modification cheval prechargee, annulation puis sauvegarde", () =>
        {
            GestionUtilisateurs.Authentifier("gestionnaire1", "PpeDemo2026!");
            int id = GestionFicheCheval.AjouterCheval(Cheval(GestionFicheEntraineur.ListerProprietaires()[0].Id, GestionFicheEntraineur.ListerEntraineurs()[0].Id));
            try
            {
                var original = GestionFicheCheval.ListerChevaux().Single(x => x.Id == id);
                using (var fenetre = new FrmCheval(original))
                {
                    fenetre.Show(); Application.DoEvents();
                    Verifier(Champ<TextBox>(fenetre,"nom").Text == original.Nom);
                    Verifier(Champ<ComboBox>(fenetre,"proprietaire").SelectedItem is Proprietaire);
                    Verifier(Champ<ComboBox>(fenetre,"entraineur").SelectedItem is Entraineur);
                    Verifier((int)Champ<ComboBox>(fenetre,"proprietaire").SelectedValue == original.Proprietaire.Id);
                    Verifier((int)Champ<ComboBox>(fenetre,"entraineur").SelectedValue == original.Entraineur.Id);
                    Champ<TextBox>(fenetre,"couleur").Text = "Noir";
                    ((Button)fenetre.CancelButton).PerformClick(); fenetre.Close();
                }
                Verifier(GestionFicheCheval.ListerChevaux().Single(x => x.Id == id).Couleur == original.Couleur);
                using (var fenetre = new FrmCheval(original))
                {
                    fenetre.Show(); Application.DoEvents();
                    Champ<TextBox>(fenetre,"couleur").Text = "Noir";
                    SauvegarderInterface(fenetre);
                }
                Verifier(GestionFicheCheval.ListerChevaux().Single(x => x.Id == id).Couleur == "Noir");
            }
            finally { Sql("DELETE dbo.cheval WHERE id_cheval=@p0",id); GestionUtilisateurs.Deconnecter(); }
        });
        Cas("Course : navigation, sélection, ajout, annulation et modification", TesterFicheCourse);
        Cas("Course : consultation sans écriture", TesterConsultantCourses);
        string synthese = (Resultats.Count - echecs) + "/" + Resultats.Count + " contrôles interface réussis.";
        Console.WriteLine(synthese);
        File.WriteAllLines(Path.Combine(dossier, "resultats-interface.txt"), Resultats.Concat(new[] { synthese }));
        return echecs == 0 ? 0 : 1;
    }

    private static void TesterEnzo(int proprietaire, int autreProprietaire, int entraineur, int chevalId)
    {
        int avantEntraineurs = Effectif("entraineur"), avantChevaux = Effectif("cheval");
        int nouveau = 0;
        Cas("Enzo : entraîneur persisté avec accents et apostrophes", () =>
        {
            nouveau = GestionFicheEntraineur.AjouterEntraineur(new Entraineur(0, " " + Prefixe + " ", " Léa d'Été ",
                new DateTime(1985,5,12), "Mme", " L'Haÿ-les-Roses "));
            var relu = GestionFicheEntraineur.ListerEntraineurs().Single(e => e.Id == nouveau);
            Verifier(relu.Nom == Prefixe && relu.Prenom == "Léa d'Été" && relu.Civilite == "Mme"
                && relu.Localisation == "L'Haÿ-les-Roses" && relu.DateNaissance == new DateTime(1985,5,12));
        });
        Cas("Enzo : validations entraîneur sans insertion", () =>
        {
            Refus<ArgumentException>(() => GestionFicheEntraineur.AjouterEntraineur(null));
            foreach (var invalide in new[] {
                new Entraineur(0," ","Léa",DateTime.Today,"Mme","Paris"),
                new Entraineur(0,Prefixe," ",DateTime.Today,"Mme","Paris"),
                new Entraineur(0,Prefixe,"Léa",DateTime.Today.AddDays(1),"Mme","Paris"),
                new Entraineur(0,Prefixe,"Léa",DateTime.Today,"autre","Paris"),
                new Entraineur(0,Prefixe,"Léa",DateTime.Today,"Mme",new string('a',81)) })
                Refus<ArgumentException>(() => GestionFicheEntraineur.AjouterEntraineur(invalide));
            Verifier(Effectif("entraineur") == avantEntraineurs + 1);
        });
        Cas("Enzo : modification conserve l'identifiant et persiste tous les champs", () =>
        {
            GestionFicheCheval.ModifierCheval(new Cheval(chevalId,Prefixe + " modifié",new DateTime(2021,4,5),
                "Noir","Obstacles","Père modifié","Mère modifiée","Mâle",ProprietaireTest(autreProprietaire),EntraineurTest(nouveau)));
            var relu = GestionFicheCheval.ListerChevaux().Single(c => c.Id == chevalId);
            Verifier(relu.Nom == Prefixe + " modifié" && relu.DateNaissance == new DateTime(2021,4,5)
                && relu.Couleur == "Noir" && relu.Specialite == "Obstacle" && relu.NomPere == "Père modifié"
                && relu.NomMere == "Mère modifiée" && relu.Sexe == "Mâle"
                && relu.Proprietaire.Id == autreProprietaire && relu.Entraineur.Id == nouveau
                && Effectif("cheval") == avantChevaux);
        });
        Cas("Enzo : modification invalide ne change pas la fiche", () =>
        {
            var avant = GestionFicheCheval.ListerChevaux().Single(c => c.Id == chevalId);
            Refus<ArgumentException>(() => GestionFicheCheval.ModifierCheval(null));
            foreach (var invalide in new[] {
                new Cheval(0,"Nom",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",ProprietaireTest(proprietaire),EntraineurTest(entraineur)),
                new Cheval(chevalId," ",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",ProprietaireTest(proprietaire),EntraineurTest(entraineur)),
                new Cheval(chevalId,"Nom",DateTime.Today.AddDays(1),"Bai","Trot","Père","Mère","Mâle",ProprietaireTest(proprietaire),EntraineurTest(entraineur)),
                new Cheval(chevalId,"Nom",DateTime.Today,"Bai","Inconnu","Père","Mère","Mâle",ProprietaireTest(proprietaire),EntraineurTest(entraineur)),
                new Cheval(chevalId,"Nom",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",ProprietaireTest(int.MaxValue),EntraineurTest(entraineur)),
                new Cheval(chevalId,"Nom",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",ProprietaireTest(proprietaire),EntraineurTest(int.MaxValue)),
                new Cheval(int.MaxValue,"Nom",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",ProprietaireTest(proprietaire),EntraineurTest(entraineur)) })
                Refus<ArgumentException>(() => GestionFicheCheval.ModifierCheval(invalide));
            var apres = GestionFicheCheval.ListerChevaux().Single(c => c.Id == chevalId);
            Verifier(avant.Nom == apres.Nom && avant.Proprietaire.Id == apres.Proprietaire.Id
                && avant.Entraineur.Id == apres.Entraineur.Id && Effectif("cheval") == avantChevaux);
        });
    }

    [STAThread]
    private static int Main(string[] args)
    {
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        dossier = args.Length > 0 ? args[0] : Path.Combine(Environment.CurrentDirectory, "work", "recette-adem");
        Directory.CreateDirectory(dossier);
        if(args.Contains("--captures"))
        {
            GestionUtilisateurs.SetchaineConnexion(new ConnectionStringSettings("CoursesHippiques", Connexion));
            Capture(new FrmConnexion(),"connexion.png");
            GestionUtilisateurs.Authentifier("gestionnaire1","PpeDemo2026!");
            Capture(new FrmCheval(),"ajout-cheval.png");
            var fenetre=new FrmAccueil();
            fenetre.Show(); Application.DoEvents();
            using(var image=new Bitmap(fenetre.Width,fenetre.Height))
            { fenetre.DrawToBitmap(image,new Rectangle(0,0,image.Width,image.Height)); image.Save(Path.Combine(dossier,"accueil.png")); }
            var navigation=(Button)typeof(FrmAccueil).GetField("navEntraineurs",System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.Instance).GetValue(fenetre);
            navigation.PerformClick(); Application.DoEvents();
            using(var image=new Bitmap(fenetre.Width,fenetre.Height))
            { fenetre.DrawToBitmap(image,new Rectangle(0,0,image.Width,image.Height)); image.Save(Path.Combine(dossier,"entraineurs.png")); }
            fenetre.Close(); fenetre.Dispose();
            Console.WriteLine("Captures des quatre ecrans enregistrees.");
            return 0;
        }
        if (args.Contains("--interface")) return TesterInterface();
        string[] tables = { "proprietaire", "entraineur", "jockey", "cheval", "course", "engagement", "utilisateur" };
        int[] avant = tables.Select(Effectif).ToArray();
        GestionUtilisateurs.SetchaineConnexion(new ConnectionStringSettings("CoursesHippiques", Connexion));
        int proprietaire = 0, proprietaireBis = 0, entraineur = 0, libre = 0, chevalId = 0;
        try
        {
            proprietaire = CreerPersonne("proprietaire");
            proprietaireBis = CreerPersonne("proprietaire");
            entraineur = CreerPersonne("entraineur");
            libre = CreerPersonne("entraineur");
            string hachage = (string)Sql("SELECT mot_de_passe FROM dbo.utilisateur WHERE identifiant=N'gestionnaire1'");
            Sql("INSERT dbo.utilisateur(identifiant,mot_de_passe,role_utilisateur) VALUES(@p0,@p1,N'gestionnaire')", Prefixe, hachage);

            Cas("Enzo : ajout entraîneur sans session refusé", () => Refus<UnauthorizedAccessException>(() => GestionFicheEntraineur.AjouterEntraineur(null)));
            Cas("Enzo : modification cheval sans session refusée", () => Refus<UnauthorizedAccessException>(() => GestionFicheCheval.ModifierCheval(null)));
            Cas("Enzo sprint 3 : liste des courses sans session refusée", () => Refus<UnauthorizedAccessException>(() => GestionFicheCourse.ListerCourses()));
            Cas("Lecture sans session refusée", () => Refus<UnauthorizedAccessException>(() => GestionFicheCheval.ListerChevaux()));
            Cas("Ajout sans session refusé", () => Refus<UnauthorizedAccessException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur))));
            Cas("Suppression sans session refusée", () => Refus<UnauthorizedAccessException>(() => GestionFicheEntraineur.SupprimerEntraineur(libre)));
            Cas("Identifiant vide refusé", () => Verifier(GestionUtilisateurs.Authentifier(" ", "x") == null));
            Cas("Identifiant trop long refusé", () => Verifier(GestionUtilisateurs.Authentifier(new string('a', 81), "x") == null));
            Cas("Compte absent refusé", () => Verifier(GestionUtilisateurs.Authentifier(Prefixe + "absent", "x") == null));
            Cas("Injection SQL refusée", () => Verifier(GestionUtilisateurs.Authentifier("admin' OR 1=1--", "x") == null));
            Cas("Mauvais mot de passe refusé", () => Verifier(GestionUtilisateurs.Authentifier("admin", "incorrect") == null));
            Cas("Compte inactif refusé", () => Verifier(GestionUtilisateurs.Authentifier("ancien_user", "PpeDemo2026!") == null));
            Cas("Connexion gestionnaire", () => Verifier(GestionUtilisateurs.Authentifier(" gestionnaire1 ", "PpeDemo2026!").Role == "gestionnaire"));
            TesterCourses();
            Cas("DAO utilisateur : compte trouvé et actif", () =>
            {
                Verifier(UtilisateurDAO.RechercherParIdentifiant("gestionnaire1").CompteActif);
            });
            Cas("DAO utilisateur : inconnu retourne null", () => Verifier(UtilisateurDAO.RechercherParIdentifiant(Prefixe + "inconnu") == null));
            Cas("Liste des propriétaires et homonymes distincts", () =>
            {
                var personnes = GestionFicheEntraineur.ListerProprietaires();
                Verifier(personnes.Count == avant[0] + 2 && personnes.Any(p => p.Id == proprietaire) && personnes.Any(p => p.Id == proprietaireBis));
            });
            Cas("Listes chevaux et entraîneurs", () => Verifier(GestionFicheCheval.ListerChevaux().Count == avant[3] && GestionFicheEntraineur.ListerEntraineurs().Count == avant[1] + 2));
            Cas("Enzo sprint 3 : toutes les courses sont listees dans l ordre", () =>
            {
                List<Course> courses = GestionFicheCourse.ListerCourses();
                Verifier(courses.Count == Effectif("course"));
                for (int i = 1; i < courses.Count; i++)
                {
                    Verifier(courses[i - 1].DateCourse <= courses[i].DateCourse);
                    if (courses[i - 1].DateCourse == courses[i].DateCourse)
                        Verifier(courses[i - 1].Id < courses[i].Id);
                }
            });
            Cas("Ajout valide : apostrophes, accents et identité SQL", () =>
            { chevalId = GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur)); Verifier(chevalId > 0); });
            Cas("Persistance de tous les champs et normalisation Galop/Plat", () =>
            {
                var relu = GestionFicheCheval.ListerChevaux().Single(c => c.Id == chevalId);
                Verifier(relu.Nom == Prefixe + " d'Été" && relu.NomPere == "Père d'Été" && relu.NomMere == "Mère d'Hiver"
                    && relu.Proprietaire.Id == proprietaire && relu.Entraineur.Id == entraineur && relu.Specialite == "Plat"
                    && relu.Sexe == "Femelle" && relu.DateNaissance == new DateTime(2022,3,14));
            });
            // REPERE C09 - Vérifie la relecture des objets et le refus des relations absentes.
            Cas("Cheval : les deux objets associés sont chargés intégralement", () =>
            {
                var cheval = GestionFicheCheval.ListerChevaux().Single(c => c.Id == chevalId);
                Proprietaire p = cheval.Proprietaire;
                Entraineur e = cheval.Entraineur;
                Verifier(p.Id == proprietaire && p.Nom == Prefixe && p.Prenom == "Léa"
                    && p.DateNaissance == new DateTime(1985,5,12) && p.Civilite == "Mme");
                Verifier(e.Id == entraineur && e.NomComplet == "Léa " + Prefixe
                    && e.DateNaissance == new DateTime(1985,5,12) && e.Civilite == "Mme"
                    && e.Localisation == "Chantilly");
            });
            Cas("Cheval : les deux relations sont obligatoires", () =>
            {
                Refus<ArgumentNullException>(() => new Cheval(0,Prefixe,DateTime.Today,"Bai","Trot",
                    "Père","Mère","Mâle",null,EntraineurTest(entraineur)));
                Refus<ArgumentNullException>(() => new Cheval(0,Prefixe,DateTime.Today,"Bai","Trot",
                    "Père","Mère","Mâle",ProprietaireTest(proprietaire),null));
            });
            Cas("Nom vide refusé", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, " "))));
            Cas("Nom à 81 caractères refusé", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, new string('a', 81)))));
            Cas("Couleur à 21 caractères refusée", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, couleur: new string('a',21)))));
            Cas("Père absent refusé", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, pere: ""))));
            Cas("Mère absente refusée", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, mere: ""))));
            Cas("Naissance future refusée", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, date: DateTime.Today.AddDays(1)))));
            Cas("Spécialité invalide refusée", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, specialite:"Inconnue"))));
            Cas("Sexe invalide refusé", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, sexe:"Inconnu"))));
            Cas("Propriétaire absent refusé", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(0, entraineur))));
            Cas("Propriétaire inexistant refusé", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(int.MaxValue, entraineur))));
            Cas("Entraîneur inexistant refusé", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire, int.MaxValue))));
            Cas("Fiche nulle refusée", () => Refus<ArgumentException>(() => GestionFicheCheval.AjouterCheval(null)));
            Cas("Les saisies invalides n'insèrent aucune ligne", () => Verifier(Effectif("cheval") == avant[3] + 1));
            Cas("Entraîneur lié protégé par BLL", () => Refus<ArgumentException>(() => GestionFicheEntraineur.SupprimerEntraineur(entraineur)));
            Cas("Entraîneur lié protégé par FK SQL", () => Refus<SqlException>(() => Sql("DELETE dbo.entraineur WHERE id_entraineur=@p0", entraineur)));
            Cas("Suppression d'un entraîneur libre", () => { GestionFicheEntraineur.SupprimerEntraineur(libre); Verifier((int)Sql("SELECT COUNT(*) FROM dbo.entraineur WHERE id_entraineur=@p0", libre) == 0); });
            Cas("Suppression répétée signalée", () => Refus<ArgumentException>(() => GestionFicheEntraineur.SupprimerEntraineur(libre)));
            Cas("Code de suppression invalide refusé", () => Refus<ArgumentException>(() => GestionFicheEntraineur.SupprimerEntraineur(0)));
            Cas("Axel : modification et persistance entraineur", () =>
            {
                GestionFicheEntraineur.ModifierEntraineur(new Entraineur(entraineur, Prefixe, "Axel", new DateTime(1988,2,3), "M", "Paris"));
                var relu = GestionFicheEntraineur.ListerEntraineurs().Single(x => x.Id == entraineur);
                Verifier(relu.Nom == Prefixe && relu.Prenom == "Axel" && relu.DateNaissance == new DateTime(1988,2,3)
                    && relu.Civilite == "M" && relu.Localisation == "Paris");
                Verifier(GestionFicheCheval.ListerChevaux().Single(x => x.Id == chevalId).Entraineur.Prenom == "Axel");
            });
            Cas("Axel : validations sans ecriture partielle", () =>
            {
                Refus<ArgumentException>(() => GestionFicheEntraineur.ModifierEntraineur(null));
                Refus<ArgumentException>(() => GestionFicheEntraineur.ModifierEntraineur(new Entraineur(entraineur," ","A",DateTime.Today,"M","Paris")));
                Refus<ArgumentException>(() => GestionFicheEntraineur.ModifierEntraineur(new Entraineur(entraineur,Prefixe,"A",DateTime.Today.AddDays(1),"M","Paris")));
                Refus<ArgumentException>(() => GestionFicheEntraineur.ModifierEntraineur(new Entraineur(entraineur,Prefixe,"A",DateTime.Today,"Homme","Paris")));
                Refus<ArgumentException>(() => GestionFicheEntraineur.ModifierEntraineur(new Entraineur(entraineur,Prefixe,new string('x',81),DateTime.Today,"M","Paris")));
                Refus<ArgumentException>(() => GestionFicheEntraineur.ModifierEntraineur(new Entraineur(entraineur,Prefixe,"A",DateTime.Today,"M"," ")));
                Verifier(GestionFicheEntraineur.ListerEntraineurs().Single(x => x.Id == entraineur).Prenom == "Axel");
            });
            Cas("Axel : fiche disparue signalee", () => Refus<ArgumentException>(() =>
                GestionFicheEntraineur.ModifierEntraineur(new Entraineur(libre,Prefixe,"A",DateTime.Today,"Mme","Paris"))));
            Cas("Axel : cheval engage protege", () =>
            {
                int engage = (int)Sql("SELECT TOP(1) id_cheval FROM dbo.engagement");
                Refus<ArgumentException>(() => GestionFicheCheval.SupprimerCheval(engage));
                Verifier((int)Sql("SELECT COUNT(*) FROM dbo.cheval WHERE id_cheval=@p0", engage) == 1);
            });
            Cas("Axel : suppression cheval libre et repetee", () =>
            {
                int temporaire = GestionFicheCheval.AjouterCheval(Cheval(proprietaire, entraineur, Prefixe + " libre"));
                GestionFicheCheval.SupprimerCheval(temporaire);
                Verifier((int)Sql("SELECT COUNT(*) FROM dbo.cheval WHERE id_cheval=@p0", temporaire) == 0);
                Refus<ArgumentException>(() => GestionFicheCheval.SupprimerCheval(temporaire));
                Refus<ArgumentException>(() => GestionFicheCheval.SupprimerCheval(0));
            });
            TesterEnzo(proprietaire, proprietaireBis, entraineur, chevalId);
            Cas("Connexion consultant", () => Verifier(GestionUtilisateurs.Authentifier("consultant1","PpeDemo2026!").Role == "consultant"));
            Cas("Axel : droits consultant", () =>
            {
                Refus<UnauthorizedAccessException>(() => GestionFicheCheval.SupprimerCheval(chevalId));
                Refus<UnauthorizedAccessException>(() => GestionFicheEntraineur.ModifierEntraineur(new Entraineur(entraineur,Prefixe,"A",DateTime.Today,"M","Paris")));
            });
            Cas("Enzo sprint 3 : le consultant peut lire les courses", () => Verifier(GestionFicheCourse.ListerCourses().Count == Effectif("course")));

            Cas("Course : consultant sans droit d’écriture", () =>
            {
                Refus<UnauthorizedAccessException>(() => GestionFicheCourse.AjouterCourse(null));
                Refus<UnauthorizedAccessException>(() => GestionFicheCourse.ModifierCourse(null));
            });
            Cas("Consultant : lecture autorisée", () => Verifier(GestionFicheEntraineur.ListerProprietaires().Count > 0));
            Cas("Consultant : ajout interdit même par BLL", () => Refus<UnauthorizedAccessException>(() => GestionFicheCheval.AjouterCheval(Cheval(proprietaire,entraineur))));
            Cas("Enzo : consultant ne peut ajouter un entraîneur", () => Refus<UnauthorizedAccessException>(() => GestionFicheEntraineur.AjouterEntraineur(null)));
            Cas("Enzo : consultant ne peut modifier un cheval", () => Refus<UnauthorizedAccessException>(() => GestionFicheCheval.ModifierCheval(null)));
            Cas("Consultant : suppression interdite même par BLL", () => Refus<UnauthorizedAccessException>(() => GestionFicheEntraineur.SupprimerEntraineur(libre)));
            Cas("Déconnexion bloque une ancienne référence de service", () => { GestionUtilisateurs.Deconnecter(); Refus<UnauthorizedAccessException>(() => GestionFicheEntraineur.ListerEntraineurs()); });
            Cas("Connexion administrateur avec collation sans casse ni accent", () => Verifier(GestionUtilisateurs.Authentifier("ÁDMIN","PpeDemo2026!").Role == "administrateur"));
            Cas("Administrateur : écriture autorisée", () => GestionUtilisateurs.ExigerAcces(true));
            Cas("Échec de connexion détruit la session précédente", () =>
            { Verifier(GestionUtilisateurs.Authentifier("admin","incorrect") == null && GestionUtilisateurs.SessionCourante == null); });
            Cas("Désactivation en cours de session prise en compte", () =>
            {
                Verifier(GestionUtilisateurs.Authentifier(Prefixe,"PpeDemo2026!") != null);
                Sql("UPDATE dbo.utilisateur SET compte_actif=0 WHERE identifiant=@p0", Prefixe);
                Refus<UnauthorizedAccessException>(() => GestionFicheCheval.ListerChevaux());
                Verifier(GestionUtilisateurs.SessionCourante == null);
            });
            Cas("Rôle inconnu refusé", () =>
            {
                Sql("UPDATE dbo.utilisateur SET compte_actif=1,role_utilisateur=N'inconnu' WHERE identifiant=@p0", Prefixe);
                Verifier(GestionUtilisateurs.Authentifier(Prefixe,"PpeDemo2026!") == null);
            });
            Cas("Hachage mal formé refusé", () =>
            {
                Sql("UPDATE dbo.utilisateur SET role_utilisateur=N'gestionnaire',mot_de_passe=N'invalide' WHERE identifiant=@p0", Prefixe);
                Verifier(GestionUtilisateurs.Authentifier(Prefixe,"PpeDemo2026!") == null);
            });
            Cas("Panne SQL détectée et configuration restaurée", () =>
            {
                GestionUtilisateurs.SetchaineConnexion(new ConnectionStringSettings("CoursesHippiques",
                    Connexion.Replace("courses_hippiques", "absence_" + Guid.NewGuid().ToString("N"))));
                try { Refus<SqlException>(() => GestionUtilisateurs.Authentifier("admin", "x")); }
                finally { GestionUtilisateurs.SetchaineConnexion(new ConnectionStringSettings("CoursesHippiques", Connexion)); }
            });
            Cas("Paramètres cryptographiques invalides refusés", () =>
            {
                Verifier(!VerificateurMotDePasse.Verifier("x", hachage.Replace("600000", "2147483647")));
                Verifier(!VerificateurMotDePasse.Verifier("x", "pbkdf2-sha256$600000$??$??"));
                Verifier(!VerificateurMotDePasse.Verifier(null,hachage));
            });
            Cas("Captures des écrans et masque de mot de passe", () =>
            {
                using (var fenetre = new FrmConnexion())
                {
                    var secret = fenetre.Controls.Find("txtMotDePasse", true).Single() as TextBox;
                    Verifier(secret != null && secret.UseSystemPasswordChar);
                }
                Capture(new FrmConnexion(), "connexion.png");
                Verifier(GestionUtilisateurs.Authentifier("gestionnaire1","PpeDemo2026!") != null);
                Capture(new FrmCheval(), "ajout-cheval.png");
                Capture(new FrmAccueil(), "accueil.png");
                Verifier(GestionUtilisateurs.SessionCourante == null);
            });
        }
        catch (Exception erreur) { Cas("Préparation de la campagne", () => { throw erreur; }); }
        finally
        {
            // Seulement les fiches créées par cette exécution ; aucun RESET de la base.
            Sql("DELETE dbo.cheval WHERE LEFT(nom_cheval,LEN(@p0))=@p0", Prefixe);
            Sql("DELETE dbo.entraineur WHERE nom_entraineur=@p0", Prefixe);
            Sql("DELETE dbo.proprietaire WHERE nom_proprietaire=@p0", Prefixe);
            Sql("DELETE dbo.utilisateur WHERE identifiant=@p0", Prefixe);
            GestionUtilisateurs.Deconnecter();
        }
        Cas("Nettoyage : effectifs initiaux conservés dans les 7 tables", () =>
        { for (int i = 0; i < tables.Length; i++) Verifier(Effectif(tables[i]) == avant[i]); });
        string synthese = (Resultats.Count - echecs) + "/" + Resultats.Count + " contrôles réussis ; " + echecs + " échec(s).";
        Console.WriteLine(synthese);
        File.WriteAllLines(Path.Combine(dossier,"resultats.txt"), Resultats.Concat(new[] { synthese }));
        return echecs == 0 ? 0 : 1;
    }
}
