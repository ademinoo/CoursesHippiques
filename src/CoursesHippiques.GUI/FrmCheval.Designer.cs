namespace CoursesHippiques.GUI
{
    partial class FrmCheval
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.Surface = new System.Windows.Forms.Panel();
            this.bandeau = new System.Windows.Forms.Label();
            this.titreFiche = new System.Windows.Forms.Label();
            this.lblCode = new System.Windows.Forms.Label();
            this.cadreCode = new System.Windows.Forms.Panel();
            this.code = new System.Windows.Forms.TextBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.cadreNom = new System.Windows.Forms.Panel();
            this.nom = new System.Windows.Forms.TextBox();
            this.lblCouleur = new System.Windows.Forms.Label();
            this.cadreCouleur = new System.Windows.Forms.Panel();
            this.couleur = new System.Windows.Forms.TextBox();
            this.lblNaissance = new System.Windows.Forms.Label();
            this.cadreNaissance = new System.Windows.Forms.Panel();
            this.naissance = new System.Windows.Forms.DateTimePicker();
            this.age = new System.Windows.Forms.Label();
            this.lblSexe = new System.Windows.Forms.Label();
            this.cadreSexe = new System.Windows.Forms.Panel();
            this.sexe = new System.Windows.Forms.ComboBox();
            this.lblSpecialite = new System.Windows.Forms.Label();
            this.cadreSpecialite = new System.Windows.Forms.Panel();
            this.specialite = new System.Windows.Forms.ComboBox();
            this.lblPere = new System.Windows.Forms.Label();
            this.cadrePere = new System.Windows.Forms.Panel();
            this.pere = new System.Windows.Forms.TextBox();
            this.lblMere = new System.Windows.Forms.Label();
            this.cadreMere = new System.Windows.Forms.Panel();
            this.mere = new System.Windows.Forms.TextBox();
            this.lblProprietaire = new System.Windows.Forms.Label();
            this.cadreProprietaire = new System.Windows.Forms.Panel();
            this.proprietaire = new System.Windows.Forms.ComboBox();
            this.lblEntraineur = new System.Windows.Forms.Label();
            this.cadreEntraineur = new System.Windows.Forms.Panel();
            this.entraineur = new System.Windows.Forms.ComboBox();
            this.aide = new System.Windows.Forms.Label();
            this.annuler = new System.Windows.Forms.Button();
            this.enregistrer = new System.Windows.Forms.Button();
            this.Surface.SuspendLayout();
            this.cadreCode.SuspendLayout();
            this.cadreNom.SuspendLayout();
            this.cadreCouleur.SuspendLayout();
            this.cadreNaissance.SuspendLayout();
            this.cadreSexe.SuspendLayout();
            this.cadreSpecialite.SuspendLayout();
            this.cadrePere.SuspendLayout();
            this.cadreMere.SuspendLayout();
            this.cadreProprietaire.SuspendLayout();
            this.cadreEntraineur.SuspendLayout();
            this.SuspendLayout();
            // Surface
            this.Surface.Controls.Add(this.titreFiche);
            this.Surface.Controls.Add(this.lblCode);
            this.Surface.Controls.Add(this.cadreCode);
            this.Surface.Controls.Add(this.lblNom);
            this.Surface.Controls.Add(this.cadreNom);
            this.Surface.Controls.Add(this.lblCouleur);
            this.Surface.Controls.Add(this.cadreCouleur);
            this.Surface.Controls.Add(this.lblNaissance);
            this.Surface.Controls.Add(this.cadreNaissance);
            this.Surface.Controls.Add(this.age);
            this.Surface.Controls.Add(this.lblSexe);
            this.Surface.Controls.Add(this.cadreSexe);
            this.Surface.Controls.Add(this.lblSpecialite);
            this.Surface.Controls.Add(this.cadreSpecialite);
            this.Surface.Controls.Add(this.lblPere);
            this.Surface.Controls.Add(this.cadrePere);
            this.Surface.Controls.Add(this.lblMere);
            this.Surface.Controls.Add(this.cadreMere);
            this.Surface.Controls.Add(this.lblProprietaire);
            this.Surface.Controls.Add(this.cadreProprietaire);
            this.Surface.Controls.Add(this.lblEntraineur);
            this.Surface.Controls.Add(this.cadreEntraineur);
            this.Surface.Controls.Add(this.aide);
            this.Surface.Controls.Add(this.annuler);
            this.Surface.Controls.Add(this.enregistrer);
            this.Surface.Location = new System.Drawing.Point(0, 34);
            this.Surface.Name = "Surface";
            this.Surface.Size = new System.Drawing.Size(520, 526);
            this.Surface.TabIndex = 0;
            this.Surface.Dock = System.Windows.Forms.DockStyle.Fill;
            // bandeau
            this.bandeau.Location = new System.Drawing.Point(0, 0);
            this.bandeau.Name = "bandeau";
            this.bandeau.Size = new System.Drawing.Size(520, 34);
            this.bandeau.TabIndex = 1;
            this.bandeau.Text = "Ajouter — Chevaux";
            this.bandeau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bandeau.BackColor = System.Drawing.Color.FromArgb(8, 38, 79);
            this.bandeau.ForeColor = System.Drawing.Color.White;
            this.bandeau.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeau.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            // titreFiche
            this.titreFiche.Location = new System.Drawing.Point(24, 16);
            this.titreFiche.Name = "titreFiche";
            this.titreFiche.Size = new System.Drawing.Size(450, 32);
            this.titreFiche.TabIndex = 0;
            this.titreFiche.Text = "Nouvelle fiche";
            this.titreFiche.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titreFiche.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            // lblCode
            this.lblCode.Location = new System.Drawing.Point(24, 58);
            this.lblCode.Name = "lblCode";
            this.lblCode.Size = new System.Drawing.Size(150, 32);
            this.lblCode.TabIndex = 1;
            this.lblCode.Text = "Code";
            this.lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreCode
            this.cadreCode.Controls.Add(this.code);
            this.cadreCode.Location = new System.Drawing.Point(184, 58);
            this.cadreCode.Name = "cadreCode";
            this.cadreCode.Size = new System.Drawing.Size(312, 32);
            this.cadreCode.TabIndex = 2;
            this.cadreCode.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            this.cadreCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreCode.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // code
            this.code.Location = new System.Drawing.Point(5, 3);
            this.code.Name = "code";
            this.code.Size = new System.Drawing.Size(300, 24);
            this.code.TabIndex = 0;
            this.code.Dock = System.Windows.Forms.DockStyle.Fill;
            this.code.Text = "Automatique";
            this.code.ReadOnly = true;
            this.code.TabStop = false;
            // lblNom
            this.lblNom.Location = new System.Drawing.Point(24, 94);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(150, 32);
            this.lblNom.TabIndex = 3;
            this.lblNom.Text = "Nom";
            this.lblNom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreNom
            this.cadreNom.Controls.Add(this.nom);
            this.cadreNom.Location = new System.Drawing.Point(184, 94);
            this.cadreNom.Name = "cadreNom";
            this.cadreNom.Size = new System.Drawing.Size(312, 32);
            this.cadreNom.TabIndex = 4;
            this.cadreNom.BackColor = System.Drawing.Color.White;
            this.cadreNom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreNom.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // nom
            this.nom.Location = new System.Drawing.Point(5, 3);
            this.nom.Name = "nom";
            this.nom.Size = new System.Drawing.Size(300, 24);
            this.nom.TabIndex = 0;
            this.nom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.nom.MaxLength = 80;
            // lblCouleur
            this.lblCouleur.Location = new System.Drawing.Point(24, 130);
            this.lblCouleur.Name = "lblCouleur";
            this.lblCouleur.Size = new System.Drawing.Size(150, 32);
            this.lblCouleur.TabIndex = 5;
            this.lblCouleur.Text = "Couleur";
            this.lblCouleur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreCouleur
            this.cadreCouleur.Controls.Add(this.couleur);
            this.cadreCouleur.Location = new System.Drawing.Point(184, 130);
            this.cadreCouleur.Name = "cadreCouleur";
            this.cadreCouleur.Size = new System.Drawing.Size(312, 32);
            this.cadreCouleur.TabIndex = 6;
            this.cadreCouleur.BackColor = System.Drawing.Color.White;
            this.cadreCouleur.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreCouleur.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // couleur
            this.couleur.Location = new System.Drawing.Point(5, 3);
            this.couleur.Name = "couleur";
            this.couleur.Size = new System.Drawing.Size(300, 24);
            this.couleur.TabIndex = 0;
            this.couleur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.couleur.MaxLength = 20;
            // lblNaissance
            this.lblNaissance.Location = new System.Drawing.Point(24, 166);
            this.lblNaissance.Name = "lblNaissance";
            this.lblNaissance.Size = new System.Drawing.Size(150, 32);
            this.lblNaissance.TabIndex = 7;
            this.lblNaissance.Text = "Naissance / âge";
            this.lblNaissance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreNaissance
            this.cadreNaissance.Controls.Add(this.naissance);
            this.cadreNaissance.Location = new System.Drawing.Point(184, 166);
            this.cadreNaissance.Name = "cadreNaissance";
            this.cadreNaissance.Size = new System.Drawing.Size(214, 32);
            this.cadreNaissance.TabIndex = 8;
            this.cadreNaissance.BackColor = System.Drawing.Color.White;
            this.cadreNaissance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreNaissance.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // naissance
            this.naissance.Location = new System.Drawing.Point(5, 3);
            this.naissance.Name = "naissance";
            this.naissance.Size = new System.Drawing.Size(202, 24);
            this.naissance.TabIndex = 0;
            this.naissance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.naissance.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.naissance.CustomFormat = "dd/MM/yyyy";
            // age
            this.age.Location = new System.Drawing.Point(410, 166);
            this.age.Name = "age";
            this.age.Size = new System.Drawing.Size(86, 32);
            this.age.TabIndex = 9;
            this.age.Text = "";
            this.age.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // lblSexe
            this.lblSexe.Location = new System.Drawing.Point(24, 202);
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Size = new System.Drawing.Size(150, 32);
            this.lblSexe.TabIndex = 10;
            this.lblSexe.Text = "Sexe";
            this.lblSexe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreSexe
            this.cadreSexe.Controls.Add(this.sexe);
            this.cadreSexe.Location = new System.Drawing.Point(184, 202);
            this.cadreSexe.Name = "cadreSexe";
            this.cadreSexe.Size = new System.Drawing.Size(312, 32);
            this.cadreSexe.TabIndex = 11;
            this.cadreSexe.BackColor = System.Drawing.Color.White;
            this.cadreSexe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreSexe.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // sexe
            this.sexe.Location = new System.Drawing.Point(5, 3);
            this.sexe.Name = "sexe";
            this.sexe.Size = new System.Drawing.Size(300, 24);
            this.sexe.TabIndex = 0;
            this.sexe.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sexe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.sexe.Items.AddRange(new object[] { "Mâle", "Femelle" });
            // lblSpecialite
            this.lblSpecialite.Location = new System.Drawing.Point(24, 238);
            this.lblSpecialite.Name = "lblSpecialite";
            this.lblSpecialite.Size = new System.Drawing.Size(150, 32);
            this.lblSpecialite.TabIndex = 12;
            this.lblSpecialite.Text = "Spécialité";
            this.lblSpecialite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreSpecialite
            this.cadreSpecialite.Controls.Add(this.specialite);
            this.cadreSpecialite.Location = new System.Drawing.Point(184, 238);
            this.cadreSpecialite.Name = "cadreSpecialite";
            this.cadreSpecialite.Size = new System.Drawing.Size(312, 32);
            this.cadreSpecialite.TabIndex = 13;
            this.cadreSpecialite.BackColor = System.Drawing.Color.White;
            this.cadreSpecialite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreSpecialite.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // specialite
            this.specialite.Location = new System.Drawing.Point(5, 3);
            this.specialite.Name = "specialite";
            this.specialite.Size = new System.Drawing.Size(300, 24);
            this.specialite.TabIndex = 0;
            this.specialite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.specialite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.specialite.Items.AddRange(new object[] { "Galop", "Obstacles", "Trot" });
            // lblPere
            this.lblPere.Location = new System.Drawing.Point(24, 274);
            this.lblPere.Name = "lblPere";
            this.lblPere.Size = new System.Drawing.Size(150, 32);
            this.lblPere.TabIndex = 14;
            this.lblPere.Text = "Nom du père";
            this.lblPere.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadrePere
            this.cadrePere.Controls.Add(this.pere);
            this.cadrePere.Location = new System.Drawing.Point(184, 274);
            this.cadrePere.Name = "cadrePere";
            this.cadrePere.Size = new System.Drawing.Size(312, 32);
            this.cadrePere.TabIndex = 15;
            this.cadrePere.BackColor = System.Drawing.Color.White;
            this.cadrePere.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadrePere.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // pere
            this.pere.Location = new System.Drawing.Point(5, 3);
            this.pere.Name = "pere";
            this.pere.Size = new System.Drawing.Size(300, 24);
            this.pere.TabIndex = 0;
            this.pere.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pere.MaxLength = 80;
            // lblMere
            this.lblMere.Location = new System.Drawing.Point(24, 310);
            this.lblMere.Name = "lblMere";
            this.lblMere.Size = new System.Drawing.Size(150, 32);
            this.lblMere.TabIndex = 16;
            this.lblMere.Text = "Nom de la mère";
            this.lblMere.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreMere
            this.cadreMere.Controls.Add(this.mere);
            this.cadreMere.Location = new System.Drawing.Point(184, 310);
            this.cadreMere.Name = "cadreMere";
            this.cadreMere.Size = new System.Drawing.Size(312, 32);
            this.cadreMere.TabIndex = 17;
            this.cadreMere.BackColor = System.Drawing.Color.White;
            this.cadreMere.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreMere.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // mere
            this.mere.Location = new System.Drawing.Point(5, 3);
            this.mere.Name = "mere";
            this.mere.Size = new System.Drawing.Size(300, 24);
            this.mere.TabIndex = 0;
            this.mere.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mere.MaxLength = 80;
            // lblProprietaire
            this.lblProprietaire.Location = new System.Drawing.Point(24, 346);
            this.lblProprietaire.Name = "lblProprietaire";
            this.lblProprietaire.Size = new System.Drawing.Size(150, 32);
            this.lblProprietaire.TabIndex = 18;
            this.lblProprietaire.Text = "Propriétaire";
            this.lblProprietaire.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreProprietaire
            this.cadreProprietaire.Controls.Add(this.proprietaire);
            this.cadreProprietaire.Location = new System.Drawing.Point(184, 346);
            this.cadreProprietaire.Name = "cadreProprietaire";
            this.cadreProprietaire.Size = new System.Drawing.Size(312, 32);
            this.cadreProprietaire.TabIndex = 19;
            this.cadreProprietaire.BackColor = System.Drawing.Color.White;
            this.cadreProprietaire.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreProprietaire.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // proprietaire
            this.proprietaire.Location = new System.Drawing.Point(5, 3);
            this.proprietaire.Name = "proprietaire";
            this.proprietaire.Size = new System.Drawing.Size(300, 24);
            this.proprietaire.TabIndex = 0;
            this.proprietaire.Dock = System.Windows.Forms.DockStyle.Fill;
            this.proprietaire.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // lblEntraineur
            this.lblEntraineur.Location = new System.Drawing.Point(24, 382);
            this.lblEntraineur.Name = "lblEntraineur";
            this.lblEntraineur.Size = new System.Drawing.Size(150, 32);
            this.lblEntraineur.TabIndex = 20;
            this.lblEntraineur.Text = "Entraîneur";
            this.lblEntraineur.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreEntraineur
            this.cadreEntraineur.Controls.Add(this.entraineur);
            this.cadreEntraineur.Location = new System.Drawing.Point(184, 382);
            this.cadreEntraineur.Name = "cadreEntraineur";
            this.cadreEntraineur.Size = new System.Drawing.Size(312, 32);
            this.cadreEntraineur.TabIndex = 21;
            this.cadreEntraineur.BackColor = System.Drawing.Color.White;
            this.cadreEntraineur.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreEntraineur.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // entraineur
            this.entraineur.Location = new System.Drawing.Point(5, 3);
            this.entraineur.Name = "entraineur";
            this.entraineur.Size = new System.Drawing.Size(300, 24);
            this.entraineur.TabIndex = 0;
            this.entraineur.Dock = System.Windows.Forms.DockStyle.Fill;
            this.entraineur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // aide
            this.aide.Location = new System.Drawing.Point(24, 430);
            this.aide.Name = "aide";
            this.aide.Size = new System.Drawing.Size(472, 24);
            this.aide.TabIndex = 22;
            this.aide.Text = "Code attribué automatiquement à l'enregistrement";
            this.aide.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.aide.ForeColor = System.Drawing.Color.FromArgb(97, 114, 138);
            this.aide.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            // annuler
            this.annuler.Location = new System.Drawing.Point(240, 466);
            this.annuler.Name = "annuler";
            this.annuler.Size = new System.Drawing.Size(120, 32);
            this.annuler.TabIndex = 23;
            this.annuler.Text = "Annuler";
            this.annuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.annuler.UseVisualStyleBackColor = false;
            this.annuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.annuler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.annuler.BackColor = System.Drawing.Color.White;
            // enregistrer
            this.enregistrer.Location = new System.Drawing.Point(376, 466);
            this.enregistrer.Name = "enregistrer";
            this.enregistrer.Size = new System.Drawing.Size(120, 32);
            this.enregistrer.TabIndex = 24;
            this.enregistrer.Text = "Enregistrer";
            this.enregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.enregistrer.UseVisualStyleBackColor = false;
            this.enregistrer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.enregistrer.BackColor = System.Drawing.Color.FromArgb(0, 93, 187);
            this.enregistrer.ForeColor = System.Drawing.Color.White;
            // FrmCheval
            this.Controls.Add(this.Surface);
            this.Controls.Add(this.bandeau);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 560);
            this.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.Name = "FrmCheval";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ajouter — Chevaux";
            this.MaximizeBox = false;
            this.AcceptButton = this.enregistrer;
            this.CancelButton = this.annuler;
            this.naissance.ValueChanged += new System.EventHandler(this.Naissance_Modifiee);
            this.Shown += new System.EventHandler(this.Formulaire_Affiche);
            this.enregistrer.Click += new System.EventHandler(this.Enregistrer);
            this.cadreEntraineur.ResumeLayout(false);
            this.cadreProprietaire.ResumeLayout(false);
            this.cadreMere.ResumeLayout(false);
            this.cadreMere.PerformLayout();
            this.cadrePere.ResumeLayout(false);
            this.cadrePere.PerformLayout();
            this.cadreSpecialite.ResumeLayout(false);
            this.cadreSexe.ResumeLayout(false);
            this.cadreNaissance.ResumeLayout(false);
            this.cadreCouleur.ResumeLayout(false);
            this.cadreCouleur.PerformLayout();
            this.cadreNom.ResumeLayout(false);
            this.cadreNom.PerformLayout();
            this.cadreCode.ResumeLayout(false);
            this.cadreCode.PerformLayout();
            this.Surface.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel Surface;
        private System.Windows.Forms.Label bandeau;
        private System.Windows.Forms.Label titreFiche;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.Panel cadreCode;
        private System.Windows.Forms.TextBox code;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Panel cadreNom;
        private System.Windows.Forms.TextBox nom;
        private System.Windows.Forms.Label lblCouleur;
        private System.Windows.Forms.Panel cadreCouleur;
        private System.Windows.Forms.TextBox couleur;
        private System.Windows.Forms.Label lblNaissance;
        private System.Windows.Forms.Panel cadreNaissance;
        private System.Windows.Forms.DateTimePicker naissance;
        private System.Windows.Forms.Label age;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.Panel cadreSexe;
        private System.Windows.Forms.ComboBox sexe;
        private System.Windows.Forms.Label lblSpecialite;
        private System.Windows.Forms.Panel cadreSpecialite;
        private System.Windows.Forms.ComboBox specialite;
        private System.Windows.Forms.Label lblPere;
        private System.Windows.Forms.Panel cadrePere;
        private System.Windows.Forms.TextBox pere;
        private System.Windows.Forms.Label lblMere;
        private System.Windows.Forms.Panel cadreMere;
        private System.Windows.Forms.TextBox mere;
        private System.Windows.Forms.Label lblProprietaire;
        private System.Windows.Forms.Panel cadreProprietaire;
        private System.Windows.Forms.ComboBox proprietaire;
        private System.Windows.Forms.Label lblEntraineur;
        private System.Windows.Forms.Panel cadreEntraineur;
        private System.Windows.Forms.ComboBox entraineur;
        private System.Windows.Forms.Label aide;
        private System.Windows.Forms.Button annuler;
        private System.Windows.Forms.Button enregistrer;
    }
}
