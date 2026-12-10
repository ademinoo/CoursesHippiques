using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public class FrmCheval : FrmFranceGalop
    {
        // REPERE A73 - Contrôles du formulaire : TextBox pour les textes, ComboBox pour les choix.
        // readonly empêche de remplacer la référence du contrôle ; sa propriété Text reste modifiable.

        private readonly TextBox nom = Champ(80), couleur = Champ(20), pere = Champ(80), mere = Champ(80);
        private readonly DateTimePicker naissance = new DateTimePicker
        {
            Format = DateTimePickerFormat.Custom,
            CustomFormat = "dd/MM/yyyy",
            Width = 370,
            Value = DateTime.Today.AddYears(-3),
            MaxDate = DateTime.Today
        };

        private readonly ComboBox specialite = Choix(), sexe = Choix(), proprietaire = Choix(), entraineur = Choix();
        private readonly Button enregistrer = ThemeFranceGalop.Bouton("Enregistrer", true);
        private readonly Button annuler = ThemeFranceGalop.Bouton("Annuler");
        private Label age;
        // REPERE A74 - PARTAGÉ - null : création d’un cheval (Adem).
        // Un objet existant : modification du cheval (Enzo).
        private Cheval chevalModifie;

        // REPERE A75 - ADEM - Construit le formulaire d’ajout et relie les événements aux méthodes.
        // Le code SQL reste dans la DAL, pas dans la création des contrôles.
        public FrmCheval()
        {
            Titrer("Ajouter — Chevaux", false);
            ClientSize = new Size(520, 560);
            MaximizeBox = false;
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Nouvelle fiche", 24, 16, 450, 32, 20, true));
            TextBox code = new TextBox { Text = "Automatique", ReadOnly = true, TabStop = false };
            AjouterLigne("Code", code, 58, true);
            AjouterLigne("Nom", nom, 94);
            AjouterLigne("Couleur", couleur, 130);
            Surface.Controls.Add(ThemeFranceGalop.Libelle("Naissance / âge", 24, 166, 150, 32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(naissance, 184, 166, 214));
            age = ThemeFranceGalop.Libelle("", 410, 166, 86, 32);
            naissance.ValueChanged += Naissance_Modifiee;
            Naissance_Modifiee(this, EventArgs.Empty);
            Surface.Controls.Add(age);
            AjouterLigne("Sexe", sexe, 202);
            AjouterLigne("Spécialité", specialite, 238);
            AjouterLigne("Nom du père", pere, 274);
            AjouterLigne("Nom de la mère", mere, 310);
            AjouterLigne("Propriétaire", proprietaire, 346);
            AjouterLigne("Entraîneur", entraineur, 382);
            specialite.Items.AddRange(new object[] { "Galop", "Obstacles", "Trot" });
            sexe.Items.AddRange(new object[] { "Mâle", "Femelle" });
            Label aide = ThemeFranceGalop.Libelle("Code attribué automatiquement à l'enregistrement", 24, 430, 472, 24, 11);
            aide.ForeColor = ThemeFranceGalop.Secondaire;
            Surface.Controls.Add(aide);
            annuler.Location = new Point(240, 466);
            annuler.Size = new Size(120, 32);
            annuler.DialogResult = DialogResult.Cancel;
            enregistrer.Location = new Point(376, 466);
            enregistrer.Size = new Size(120, 32);
            Surface.Controls.Add(annuler);
            Surface.Controls.Add(enregistrer);
            AcceptButton = enregistrer;
            CancelButton = annuler;
            enregistrer.Click += Enregistrer;
            Shown += Formulaire_Affiche;
        }

        // REPERE E05 - ENZO - Réutilise le formulaire et le préremplit pour une modification.
        // : this() exécute d’abord le constructeur sans paramètre.
        public FrmCheval(Cheval cheval) : this()
        {
            if (cheval == null)
                throw new ArgumentNullException(nameof(cheval));
            chevalModifie = cheval;
            Titrer("Modifier — Chevaux", false);
            foreach (Control controle in Surface.Controls)
                if (controle is Label && controle.Text == "Nouvelle fiche")
                    controle.Text = "Modifier la fiche";
            // Le code reste visible mais ne peut pas etre modifie.
            foreach (Control controle in Surface.Controls)
                foreach (Control enfant in controle.Controls)
                    if (enfant is TextBox && enfant.Text == "Automatique")
                        enfant.Text = cheval.Id.ToString();
            foreach (Control controle in Surface.Controls)
                if (controle is Label && controle.Text.StartsWith("Code attribué"))
                    controle.Text = "Le code du cheval est conservé.";
            nom.Text = cheval.Nom;
            couleur.Text = cheval.Couleur;
            pere.Text = cheval.NomPere;
            mere.Text = cheval.NomMere;
            naissance.MinDate = DateTimePicker.MinimumDateTime;
            if (cheval.DateNaissance > naissance.MaxDate)
                naissance.MaxDate = cheval.DateNaissance;
            naissance.Value = cheval.DateNaissance;
            sexe.SelectedItem = cheval.Sexe;
            specialite.SelectedItem = cheval.Specialite == "Plat" ? "Galop"
                : cheval.Specialite == "Obstacle" ? "Obstacles" : cheval.Specialite;
        }

        // REPERE A76 - Place le libellé et le contrôle de saisie sur une ligne du formulaire.
        private void AjouterLigne(string titre, Control controle, int y, bool grise = false)
        {
            Surface.Controls.Add(ThemeFranceGalop.Libelle(titre, 24, y, 150, 32));
            Surface.Controls.Add(ThemeFranceGalop.Encadrer(controle, 184, y, 312, 32, grise));
        }

        // REPERE A77 - Crée une TextBox dont MaxLength limite la saisie. La BLL revérifie cette limite.
        private static TextBox Champ(int maximum)
        {
            return new TextBox { MaxLength = maximum, Width = 370 };
        }
        // REPERE A78 - Crée une liste fermée : on choisit une valeur existante au lieu de taper librement.
        private static ComboBox Choix()
        {
            return new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 370 };
        }
        // REPERE A79 - Met à jour l’âge affiché après un changement de date de naissance.
        private void Naissance_Modifiee(object sender, EventArgs e)
        {
            int ans = DateTime.Today.Year - naissance.Value.Year;
            if (naissance.Value.Date > DateTime.Today.AddYears(-ans))
                ans--;
            age.Text = ans + " ans";
        }

        // REPERE A80 - L’événement Shown déclenche le chargement des propriétaires et entraîneurs.
        private void Formulaire_Affiche(object sender, EventArgs e)
        {
            ChargerReferences();
        }

        // REPERE A81 - ADEM - Récupère les personnes via la BLL et les affecte aux ComboBox.
        // DisplayMember choisit le texte affiché ; ValueMember choisit la clé récupérée.
        private void ChargerReferences()
        {
            try
            {
                GestionUtilisateurs.ExigerAcces(true);
                List<Proprietaire> proprietaires = GestionFiches.ListerProprietaires();
                List<Entraineur> entraineurs = GestionFiches.ListerEntraineurs();
                // REPERE A83 - Les listes affichent Libelle mais gardent Id.
                // Un propriétaire homonyme est donc identifié par sa clé, pas par son nom.
                proprietaire.DisplayMember = "Libelle";
                entraineur.DisplayMember = "Libelle";
                proprietaire.ValueMember = "Id";
                entraineur.ValueMember = "Id";
                proprietaire.DataSource = proprietaires;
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
                    DialogueFranceGalop.Informer(this, "Ajout impossible", "Un propriétaire et un entraîneur doivent exister avant l'ajout d'un cheval.");
                }
            }
            catch (Exception erreur) { enregistrer.Enabled = false; ErreursInterface.Afficher(this, erreur); }
        }

        // REPERE A82 - PARTAGÉ - Construit le BO depuis les champs du formulaire.
        // Sans cheval existant : ajout d’Adem ; sinon : modification d’Enzo.
        private void Enregistrer(object sender, EventArgs e)
        {
            if (proprietaire.SelectedItem == null || entraineur.SelectedItem == null
                || sexe.SelectedItem == null || specialite.SelectedItem == null)
            {
                DialogueFranceGalop.Informer(this, "Saisie incomplète", "Choisis la spécialité, le sexe, le propriétaire et l'entraîneur.", true);
                return;
            }
            int code = 0;
            if (chevalModifie != null)
                code = chevalModifie.Id;
            // REPERE A84 - L’ordre des paramètres correspond au constructeur de BO/Cheval.cs.
            // SelectedValue est converti en int car les clés SQL sont des entiers.
            Cheval cheval = new Cheval(code, nom.Text, naissance.Value, couleur.Text,
                specialite.SelectedItem.ToString(), pere.Text, mere.Text, sexe.SelectedItem.ToString(),
                (int)proprietaire.SelectedValue, (int)entraineur.SelectedValue);
            enregistrer.Enabled = false;
            try
            {
                if (chevalModifie == null)
                {
                    // REPERE A85 - ADEM - La BLL valide puis insère. L’entier renvoyé est le code créé par SQL Server.
                    int id = GestionFiches.AjouterCheval(cheval);
                    DialogueFranceGalop.Informer(this, "Ajout effectué", "Le cheval a été enregistré sous le code " + id + ".");
                }
                else
                {
                    GestionFiches.ModifierCheval(cheval);
                    DialogueFranceGalop.Informer(this, "Modification effectuée", "Le cheval a été modifié.");
                }
                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception erreur) { ErreursInterface.Afficher(this, erreur); }
            finally { enregistrer.Enabled = true; }
        }

    }
}
