using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using CoursesHippiques.BO;
using CoursesHippiques.BLL;
using CoursesHippiques.DAL;
using CoursesHippiques.GUI;

// Programme de tests uniquement. Le demarrage de l application est dans src/CoursesHippiques.GUI/Program.cs.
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
            return commande.ExecuteScalar();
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
    private static Cheval Cheval(int proprietaire, int entraineur, string nom = null, string couleur = "Bai",
        string specialite = "Galop", string sexe = "Femelle", DateTime? date = null, string pere = "Père d'Été", string mere = "Mère d'Hiver")
    {
        return new Cheval(0, nom ?? Prefixe + " d'Été", date ?? new DateTime(2022, 3, 14), couleur,
            specialite, pere, mere, sexe, proprietaire, entraineur);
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
        return typeof(FrmCheval).GetField(nom, System.Reflection.BindingFlags.Instance |
            System.Reflection.BindingFlags.NonPublic).GetValue(fenetre) as T;
    }

    private static int TesterInterface()
    {
        var services = new ServicesApplication(Connexion);
        Cas("Interface : champs vides signalés sans connexion", () =>
        {
            using (var fenetre = new FrmConnexion(services))
            {
                fenetre.Show(); Application.DoEvents();
                ((Button)fenetre.Controls.Find("btnConnexion", true).Single()).PerformClick();
                Verifier(fenetre.Controls.Find("lblMessage", true).Single().Text.Contains("Renseigne"));
                Verifier(services.Authentification.SessionCourante == null);
                fenetre.Close();
            }
        });
        Cas("Interface : connexion refusée et mot de passe effacé", () =>
        {
            using (var fenetre = new FrmConnexion(services))
            {
                fenetre.Show(); Application.DoEvents();
                var secret = (TextBox)fenetre.Controls.Find("txtMotDePasse", true).Single();
                var bouton = (Button)fenetre.Controls.Find("btnConnexion", true).Single();
                fenetre.Controls.Find("txtIdentifiant", true).Single().Text = "admin";
                secret.Text = "incorrect"; bouton.PerformClick();
                Attendre(() => bouton.Enabled);
                Verifier(secret.Text == "" && services.Authentification.SessionCourante == null);
                Verifier(fenetre.Controls.Find("lblMessage", true).Single().Text.Contains("refusée"));
                fenetre.Close();
            }
        });
        Cas("Interface : connexion par bouton, accueil, fermeture et session détruite", () =>
        {
            using (var fenetre = new FrmConnexion(services))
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
                Verifier(fenetre.Visible && services.Authentification.SessionCourante == null);
                fenetre.Close();
            }
        });
        Cas("Interface : références chargées, sélections obligatoires et annulation sans insertion", () =>
        {
            services.Authentification.Authentifier("gestionnaire1", "PpeDemo2026!");
            int avant = Effectif("cheval");
            using (var fenetre = new FrmCheval(services))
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
            services.Authentification.Deconnecter();
        });
        Cas("Maquette : fiche entraîneur, chevaux liés et double clic vers la fiche cheval", () =>
        {
            services.Authentification.Authentifier("gestionnaire1","PpeDemo2026!");
            using(var fenetre = new FrmAccueil(services))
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
                services.Authentification.Authentifier("gestionnaire1", "PpeDemo2026!");
                var original = services.Fiches.ListerEntraineurs().Single(x => x.Id == id);
                var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
                using (var fenetre = new FrmEntraineur(services, original))
                {
                    fenetre.Show(); Application.DoEvents();
                    var nom = (TextBox)typeof(FrmEntraineur).GetField("nom", flags).GetValue(fenetre);
                    using (var image = new Bitmap(fenetre.Width, fenetre.Height))
                    { fenetre.DrawToBitmap(image, new Rectangle(0,0,image.Width,image.Height)); image.Save(Path.Combine(dossier,"modification-entraineur.png")); }
                    Verifier(nom.Text == Prefixe);
                    nom.Text = "Ne pas enregistrer";
                    ((Button)fenetre.CancelButton).PerformClick(); fenetre.Close();
                }
                Verifier(services.Fiches.ListerEntraineurs().Single(x => x.Id == id).Nom == Prefixe);
                using (var fenetre = new FrmEntraineur(services, original))
                {
                    fenetre.Show(); Application.DoEvents();
                    ((TextBox)typeof(FrmEntraineur).GetField("localisation", flags).GetValue(fenetre)).Text = "Deauville";
                    ((Button)fenetre.AcceptButton).PerformClick();
                    Attendre(() => fenetre.DialogResult == DialogResult.OK);
                }
                Verifier(services.Fiches.ListerEntraineurs().Single(x => x.Id == id).Localisation == "Deauville");
            }
            finally { Sql("DELETE dbo.entraineur WHERE id_entraineur=@p0", id); services.Authentification.Deconnecter(); }
        });
        Cas("Axel interface : annulation puis confirmation suppression cheval", () =>
        {
            services.Authentification.Authentifier("gestionnaire1", "PpeDemo2026!");
            var personnes = services.Fiches.ListerProprietaires();
            var entraineurs = services.Fiches.ListerEntraineurs();
            int id = services.Fiches.AjouterCheval(Cheval(personnes[0].Id, entraineurs[0].Id, Prefixe + " UI"));
            try
            {
                using (var fenetre = new FrmAccueil(services))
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
            finally { Sql("DELETE dbo.cheval WHERE id_cheval=@p0",id); services.Authentification.Deconnecter(); }
        });
        string synthese = (Resultats.Count - echecs) + "/" + Resultats.Count + " contrôles interface réussis.";
        Console.WriteLine(synthese);
        File.WriteAllLines(Path.Combine(dossier, "resultats-interface.txt"), Resultats.Concat(new[] { synthese }));
        return echecs == 0 ? 0 : 1;
    }

    private static void TesterEnzo(ServicesApplication services, int proprietaire, int autreProprietaire, int entraineur, int chevalId)
    {
        int avantEntraineurs = Effectif("entraineur"), avantChevaux = Effectif("cheval");
        int nouveau = 0;
        Cas("Enzo : entraîneur persisté avec accents et apostrophes", () =>
        {
            nouveau = services.Fiches.AjouterEntraineur(new Entraineur(0, " " + Prefixe + " ", " Léa d'Été ",
                new DateTime(1985,5,12), "Mme", " L'Haÿ-les-Roses "));
            var relu = services.Fiches.ListerEntraineurs().Single(e => e.Id == nouveau);
            Verifier(relu.Nom == Prefixe && relu.Prenom == "Léa d'Été" && relu.Civilite == "Mme"
                && relu.Localisation == "L'Haÿ-les-Roses" && relu.DateNaissance == new DateTime(1985,5,12));
        });
        Cas("Enzo : validations entraîneur sans insertion", () =>
        {
            Refus<RegleMetierException>(() => services.Fiches.AjouterEntraineur(null));
            foreach (var invalide in new[] {
                new Entraineur(0," ","Léa",DateTime.Today,"Mme","Paris"),
                new Entraineur(0,Prefixe," ",DateTime.Today,"Mme","Paris"),
                new Entraineur(0,Prefixe,"Léa",DateTime.Today.AddDays(1),"Mme","Paris"),
                new Entraineur(0,Prefixe,"Léa",DateTime.Today,"autre","Paris"),
                new Entraineur(0,Prefixe,"Léa",DateTime.Today,"Mme",new string('a',81)) })
                Refus<RegleMetierException>(() => services.Fiches.AjouterEntraineur(invalide));
            Verifier(Effectif("entraineur") == avantEntraineurs + 1);
        });
        Cas("Enzo : modification conserve l'identifiant et persiste tous les champs", () =>
        {
            services.Fiches.ModifierCheval(new Cheval(chevalId,Prefixe + " modifié",new DateTime(2021,4,5),
                "Noir","Obstacles","Père modifié","Mère modifiée","Mâle",autreProprietaire,nouveau));
            var relu = services.Fiches.ListerChevaux().Single(c => c.Id == chevalId);
            Verifier(relu.Nom == Prefixe + " modifié" && relu.DateNaissance == new DateTime(2021,4,5)
                && relu.Couleur == "Noir" && relu.Specialite == "Obstacle" && relu.NomPere == "Père modifié"
                && relu.NomMere == "Mère modifiée" && relu.Sexe == "Mâle"
                && relu.IdProprietaire == autreProprietaire && relu.IdEntraineur == nouveau
                && Effectif("cheval") == avantChevaux);
        });
        Cas("Enzo : modification invalide ne change pas la fiche", () =>
        {
            var avant = services.Fiches.ListerChevaux().Single(c => c.Id == chevalId);
            Refus<RegleMetierException>(() => services.Fiches.ModifierCheval(null));
            foreach (var invalide in new[] {
                new Cheval(0,"Nom",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",proprietaire,entraineur),
                new Cheval(chevalId," ",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",proprietaire,entraineur),
                new Cheval(chevalId,"Nom",DateTime.Today.AddDays(1),"Bai","Trot","Père","Mère","Mâle",proprietaire,entraineur),
                new Cheval(chevalId,"Nom",DateTime.Today,"Bai","Inconnu","Père","Mère","Mâle",proprietaire,entraineur),
                new Cheval(chevalId,"Nom",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",int.MaxValue,entraineur),
                new Cheval(chevalId,"Nom",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",proprietaire,int.MaxValue),
                new Cheval(int.MaxValue,"Nom",DateTime.Today,"Bai","Trot","Père","Mère","Mâle",proprietaire,entraineur) })
                Refus<RegleMetierException>(() => services.Fiches.ModifierCheval(invalide));
            var apres = services.Fiches.ListerChevaux().Single(c => c.Id == chevalId);
            Verifier(avant.Nom == apres.Nom && avant.IdProprietaire == apres.IdProprietaire
                && avant.IdEntraineur == apres.IdEntraineur && Effectif("cheval") == avantChevaux);
        });
    }

    [STAThread]
    private static int Main(string[] args)
    {
        if (args.Contains("--sans-base"))
        {
            var sansSession = new ServicesApplication(Connexion);
            Cas("Enzo : ajout entraîneur sans session refusé", () =>
                Refus<AccesRefuseException>(() => sansSession.Fiches.AjouterEntraineur(null)));
            Cas("Enzo : modification cheval sans session refusée", () =>
                Refus<AccesRefuseException>(() => sansSession.Fiches.ModifierCheval(null)));
            return echecs == 0 ? 0 : 1;
        }
        Application.EnableVisualStyles();
        Application.SetCompatibleTextRenderingDefault(false);
        dossier = args.Length > 0 ? args[0] : Path.Combine(Environment.CurrentDirectory, "work", "recette-adem");
        Directory.CreateDirectory(dossier);
        if(args.Contains("--captures"))
        {
            var application=new ServicesApplication(Connexion);
            Capture(new FrmConnexion(application),"connexion.png");
            application.Authentification.Authentifier("gestionnaire1","PpeDemo2026!");
            Capture(new FrmCheval(application),"ajout-cheval.png");
            var fenetre=new FrmAccueil(application);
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
        var services = new ServicesApplication(Connexion);
        int proprietaire = 0, proprietaireBis = 0, entraineur = 0, libre = 0, chevalId = 0;
        try
        {
            proprietaire = CreerPersonne("proprietaire");
            proprietaireBis = CreerPersonne("proprietaire");
            entraineur = CreerPersonne("entraineur");
            libre = CreerPersonne("entraineur");
            string hachage = (string)Sql("SELECT mot_de_passe FROM dbo.utilisateur WHERE identifiant=N'gestionnaire1'");
            Sql("INSERT dbo.utilisateur(identifiant,mot_de_passe,role_utilisateur) VALUES(@p0,@p1,N'gestionnaire')", Prefixe, hachage);

            Cas("Lecture sans session refusée", () => Refus<AccesRefuseException>(() => services.Fiches.ListerChevaux()));
            Cas("Ajout sans session refusé", () => Refus<AccesRefuseException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur))));
            Cas("Suppression sans session refusée", () => Refus<AccesRefuseException>(() => services.Fiches.SupprimerEntraineur(libre)));
            Cas("Identifiant vide refusé", () => Verifier(services.Authentification.Authentifier(" ", "x") == null));
            Cas("Identifiant trop long refusé", () => Verifier(services.Authentification.Authentifier(new string('a', 81), "x") == null));
            Cas("Compte absent refusé", () => Verifier(services.Authentification.Authentifier(Prefixe + "absent", "x") == null));
            Cas("Injection SQL refusée", () => Verifier(services.Authentification.Authentifier("admin' OR 1=1--", "x") == null));
            Cas("Mauvais mot de passe refusé", () => Verifier(services.Authentification.Authentifier("admin", "incorrect") == null));
            Cas("Compte inactif refusé", () => Verifier(services.Authentification.Authentifier("ancien_user", "PpeDemo2026!") == null));
            Cas("Connexion gestionnaire", () => Verifier(services.Authentification.Authentifier(" gestionnaire1 ", "PpeDemo2026!").Role == "gestionnaire"));
            Cas("DAO utilisateur : compte trouvé et actif", () =>
            {
                var dao = new UtilisateurDAO(new FabriqueConnexion(Connexion));
                Verifier(dao.RechercherParIdentifiant("gestionnaire1").CompteActif);
            });
            Cas("DAO utilisateur : inconnu retourne null", () => Verifier(new UtilisateurDAO(new FabriqueConnexion(Connexion)).RechercherParIdentifiant(Prefixe + "inconnu") == null));
            Cas("Liste des propriétaires et homonymes distincts", () =>
            {
                var personnes = services.Fiches.ListerProprietaires();
                Verifier(personnes.Count == avant[0] + 2 && personnes.Any(p => p.Id == proprietaire) && personnes.Any(p => p.Id == proprietaireBis));
            });
            Cas("Listes chevaux et entraîneurs", () => Verifier(services.Fiches.ListerChevaux().Count == avant[3] && services.Fiches.ListerEntraineurs().Count == avant[1] + 2));
            Cas("Ajout valide : apostrophes, accents et identité SQL", () =>
            { chevalId = services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur)); Verifier(chevalId > 0); });
            Cas("Persistance de tous les champs et normalisation Galop/Plat", () =>
            {
                var relu = services.Fiches.ListerChevaux().Single(c => c.Id == chevalId);
                Verifier(relu.Nom == Prefixe + " d'Été" && relu.NomPere == "Père d'Été" && relu.NomMere == "Mère d'Hiver"
                    && relu.IdProprietaire == proprietaire && relu.IdEntraineur == entraineur && relu.Specialite == "Plat"
                    && relu.Sexe == "Femelle" && relu.DateNaissance == new DateTime(2022,3,14));
            });
            Cas("Nom vide refusé", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, " "))));
            Cas("Nom à 81 caractères refusé", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, new string('a', 81)))));
            Cas("Couleur à 21 caractères refusée", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, couleur: new string('a',21)))));
            Cas("Père absent refusé", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, pere: ""))));
            Cas("Mère absente refusée", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, mere: ""))));
            Cas("Naissance future refusée", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, date: DateTime.Today.AddDays(1)))));
            Cas("Spécialité invalide refusée", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, specialite:"Inconnue"))));
            Cas("Sexe invalide refusé", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, sexe:"Inconnu"))));
            Cas("Propriétaire absent refusé", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(0, entraineur))));
            Cas("Propriétaire inexistant refusé", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(int.MaxValue, entraineur))));
            Cas("Entraîneur inexistant refusé", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire, int.MaxValue))));
            Cas("Fiche nulle refusée", () => Refus<RegleMetierException>(() => services.Fiches.AjouterCheval(null)));
            Cas("Les saisies invalides n'insèrent aucune ligne", () => Verifier(Effectif("cheval") == avant[3] + 1));
            Cas("Entraîneur lié protégé par BLL", () => Refus<RegleMetierException>(() => services.Fiches.SupprimerEntraineur(entraineur)));
            Cas("Entraîneur lié protégé par FK SQL", () => Refus<SqlException>(() => Sql("DELETE dbo.entraineur WHERE id_entraineur=@p0", entraineur)));
            Cas("Suppression d'un entraîneur libre", () => { services.Fiches.SupprimerEntraineur(libre); Verifier((int)Sql("SELECT COUNT(*) FROM dbo.entraineur WHERE id_entraineur=@p0", libre) == 0); });
            Cas("Suppression répétée signalée", () => Refus<RegleMetierException>(() => services.Fiches.SupprimerEntraineur(libre)));
            Cas("Code de suppression invalide refusé", () => Refus<RegleMetierException>(() => services.Fiches.SupprimerEntraineur(0)));
            Cas("Axel : modification et persistance entraineur", () =>
            {
                services.Fiches.ModifierEntraineur(new Entraineur(entraineur, Prefixe, "Axel", new DateTime(1988,2,3), "M", "Paris"));
                var relu = services.Fiches.ListerEntraineurs().Single(x => x.Id == entraineur);
                Verifier(relu.Nom == Prefixe && relu.Prenom == "Axel" && relu.DateNaissance == new DateTime(1988,2,3)
                    && relu.Civilite == "M" && relu.Localisation == "Paris");
                Verifier(services.Fiches.ListerChevaux().Single(x => x.Id == chevalId).Entraineur.Contains("Axel"));
            });
            Cas("Axel : validations sans ecriture partielle", () =>
            {
                Refus<RegleMetierException>(() => services.Fiches.ModifierEntraineur(null));
                Refus<RegleMetierException>(() => services.Fiches.ModifierEntraineur(new Entraineur(entraineur," ","A",DateTime.Today,"M","Paris")));
                Refus<RegleMetierException>(() => services.Fiches.ModifierEntraineur(new Entraineur(entraineur,Prefixe,"A",DateTime.Today.AddDays(1),"M","Paris")));
                Refus<RegleMetierException>(() => services.Fiches.ModifierEntraineur(new Entraineur(entraineur,Prefixe,"A",DateTime.Today,"Homme","Paris")));
                Refus<RegleMetierException>(() => services.Fiches.ModifierEntraineur(new Entraineur(entraineur,Prefixe,new string('x',81),DateTime.Today,"M","Paris")));
                Refus<RegleMetierException>(() => services.Fiches.ModifierEntraineur(new Entraineur(entraineur,Prefixe,"A",DateTime.Today,"M"," ")));
                Verifier(services.Fiches.ListerEntraineurs().Single(x => x.Id == entraineur).Prenom == "Axel");
            });
            Cas("Axel : fiche disparue signalee", () => Refus<RegleMetierException>(() =>
                services.Fiches.ModifierEntraineur(new Entraineur(libre,Prefixe,"A",DateTime.Today,"Mme","Paris"))));
            Cas("Axel : cheval engage protege", () =>
            {
                int engage = (int)Sql("SELECT TOP(1) id_cheval FROM dbo.engagement");
                Refus<RegleMetierException>(() => services.Fiches.SupprimerCheval(engage));
                Verifier((int)Sql("SELECT COUNT(*) FROM dbo.cheval WHERE id_cheval=@p0", engage) == 1);
            });
            Cas("Axel : suppression cheval libre et repetee", () =>
            {
                int temporaire = services.Fiches.AjouterCheval(Cheval(proprietaire, entraineur, Prefixe + " libre"));
                services.Fiches.SupprimerCheval(temporaire);
                Verifier((int)Sql("SELECT COUNT(*) FROM dbo.cheval WHERE id_cheval=@p0", temporaire) == 0);
                Refus<RegleMetierException>(() => services.Fiches.SupprimerCheval(temporaire));
                Refus<RegleMetierException>(() => services.Fiches.SupprimerCheval(0));
            });

            TesterEnzo(services, proprietaire, proprietaireBis, entraineur, chevalId);
            Cas("Connexion consultant", () => Verifier(services.Authentification.Authentifier("consultant1","PpeDemo2026!").Role == "consultant"));
            Cas("Axel : droits consultant", () =>
            {
                Refus<AccesRefuseException>(() => services.Fiches.SupprimerCheval(chevalId));
                Refus<AccesRefuseException>(() => services.Fiches.ModifierEntraineur(new Entraineur(entraineur,Prefixe,"A",DateTime.Today,"M","Paris")));
            });
            Cas("Consultant : lecture autorisée", () => Verifier(services.Fiches.ListerProprietaires().Count > 0));
            Cas("Consultant : ajout interdit même par BLL", () => Refus<AccesRefuseException>(() => services.Fiches.AjouterCheval(Cheval(proprietaire,entraineur))));
            Cas("Enzo : consultant ne peut ajouter un entraîneur", () => Refus<AccesRefuseException>(() => services.Fiches.AjouterEntraineur(null)));
            Cas("Enzo : consultant ne peut modifier un cheval", () => Refus<AccesRefuseException>(() => services.Fiches.ModifierCheval(null)));
            Cas("Consultant : suppression interdite même par BLL", () => Refus<AccesRefuseException>(() => services.Fiches.SupprimerEntraineur(libre)));
            Cas("Déconnexion bloque une ancienne référence de service", () => { services.Authentification.Deconnecter(); Refus<AccesRefuseException>(() => services.Fiches.ListerEntraineurs()); });
            Cas("Connexion administrateur avec collation sans casse ni accent", () => Verifier(services.Authentification.Authentifier("ÁDMIN","PpeDemo2026!").Role == "administrateur"));
            Cas("Administrateur : écriture autorisée", () => services.Authentification.ExigerAcces(true));
            Cas("Échec de connexion détruit la session précédente", () =>
            { Verifier(services.Authentification.Authentifier("admin","incorrect") == null && services.Authentification.SessionCourante == null); });
            Cas("Désactivation en cours de session prise en compte", () =>
            {
                Verifier(services.Authentification.Authentifier(Prefixe,"PpeDemo2026!") != null);
                Sql("UPDATE dbo.utilisateur SET compte_actif=0 WHERE identifiant=@p0", Prefixe);
                Refus<AccesRefuseException>(() => services.Fiches.ListerChevaux());
                Verifier(services.Authentification.SessionCourante == null);
            });
            Cas("Rôle inconnu refusé", () =>
            {
                Sql("UPDATE dbo.utilisateur SET compte_actif=1,role_utilisateur=N'inconnu' WHERE identifiant=@p0", Prefixe);
                Verifier(services.Authentification.Authentifier(Prefixe,"PpeDemo2026!") == null);
            });
            Cas("Hachage mal formé refusé", () =>
            {
                Sql("UPDATE dbo.utilisateur SET role_utilisateur=N'gestionnaire',mot_de_passe=N'invalide' WHERE identifiant=@p0", Prefixe);
                Verifier(services.Authentification.Authentifier(Prefixe,"PpeDemo2026!") == null);
            });
            Cas("Panne SQL traduite en erreur applicative", () =>
            {
                var indisponible = new ServicesApplication(Connexion.Replace("courses_hippiques", "absence_" + Guid.NewGuid().ToString("N")));
                Refus<DonneesIndisponiblesException>(() => indisponible.Authentification.Authentifier("admin","x"));
            });
            Cas("Paramètres cryptographiques invalides refusés", () =>
            {
                Verifier(!VerificateurMotDePasse.Verifier("x", hachage.Replace("600000", "2147483647")));
                Verifier(!VerificateurMotDePasse.Verifier("x", "pbkdf2-sha256$600000$??$??"));
                Verifier(!VerificateurMotDePasse.Verifier(null,hachage));
            });
            Cas("Captures des écrans et masque de mot de passe", () =>
            {
                using (var fenetre = new FrmConnexion(services))
                {
                    var secret = fenetre.Controls.Find("txtMotDePasse", true).Single() as TextBox;
                    Verifier(secret != null && secret.UseSystemPasswordChar);
                }
                Capture(new FrmConnexion(services), "connexion.png");
                Verifier(services.Authentification.Authentifier("gestionnaire1","PpeDemo2026!") != null);
                Capture(new FrmCheval(services), "ajout-cheval.png");
                Capture(new FrmAccueil(services), "accueil.png");
                Verifier(services.Authentification.SessionCourante == null);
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
            services.Authentification.Deconnecter();
        }
        Cas("Nettoyage : effectifs initiaux conservés dans les 7 tables", () =>
        { for (int i = 0; i < tables.Length; i++) Verifier(Effectif(tables[i]) == avant[i]); });
        string synthese = (Resultats.Count - echecs) + "/" + Resultats.Count + " contrôles réussis ; " + echecs + " échec(s).";
        Console.WriteLine(synthese);
        File.WriteAllLines(Path.Combine(dossier,"resultats.txt"), Resultats.Concat(new[] { synthese }));
        return echecs == 0 ? 0 : 1;
    }
}
