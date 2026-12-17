namespace CoursesHippiques.GUI
{
    partial class FrmEntraineur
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
            this.lblPrenom = new System.Windows.Forms.Label();
            this.cadrePrenom = new System.Windows.Forms.Panel();
            this.prenom = new System.Windows.Forms.TextBox();
            this.lblNaissance = new System.Windows.Forms.Label();
            this.cadreNaissance = new System.Windows.Forms.Panel();
            this.naissance = new System.Windows.Forms.DateTimePicker();
            this.lblCivilite = new System.Windows.Forms.Label();
            this.cadreCivilite = new System.Windows.Forms.Panel();
            this.civilite = new System.Windows.Forms.ComboBox();
            this.lblLocalisation = new System.Windows.Forms.Label();
            this.cadreLocalisation = new System.Windows.Forms.Panel();
            this.localisation = new System.Windows.Forms.TextBox();
            this.annuler = new System.Windows.Forms.Button();
            this.enregistrer = new System.Windows.Forms.Button();
            this.Surface.SuspendLayout();
            this.cadreCode.SuspendLayout();
            this.cadreNom.SuspendLayout();
            this.cadrePrenom.SuspendLayout();
            this.cadreNaissance.SuspendLayout();
            this.cadreCivilite.SuspendLayout();
            this.cadreLocalisation.SuspendLayout();
            this.SuspendLayout();
            // Surface
            this.Surface.Controls.Add(this.titreFiche);
            this.Surface.Controls.Add(this.lblCode);
            this.Surface.Controls.Add(this.cadreCode);
            this.Surface.Controls.Add(this.lblNom);
            this.Surface.Controls.Add(this.cadreNom);
            this.Surface.Controls.Add(this.lblPrenom);
            this.Surface.Controls.Add(this.cadrePrenom);
            this.Surface.Controls.Add(this.lblNaissance);
            this.Surface.Controls.Add(this.cadreNaissance);
            this.Surface.Controls.Add(this.lblCivilite);
            this.Surface.Controls.Add(this.cadreCivilite);
            this.Surface.Controls.Add(this.lblLocalisation);
            this.Surface.Controls.Add(this.cadreLocalisation);
            this.Surface.Controls.Add(this.annuler);
            this.Surface.Controls.Add(this.enregistrer);
            this.Surface.Location = new System.Drawing.Point(0, 34);
            this.Surface.Name = "Surface";
            this.Surface.Size = new System.Drawing.Size(520, 396);
            this.Surface.TabIndex = 0;
            this.Surface.Dock = System.Windows.Forms.DockStyle.Fill;
            // bandeau
            this.bandeau.Location = new System.Drawing.Point(0, 0);
            this.bandeau.Name = "bandeau";
            this.bandeau.Size = new System.Drawing.Size(520, 34);
            this.bandeau.TabIndex = 1;
            this.bandeau.Text = "Ajouter — Entraîneurs";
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
            this.titreFiche.Text = "Nouvel entraîneur";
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
            this.cadreCode.BackColor = System.Drawing.Color.White;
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
            // lblPrenom
            this.lblPrenom.Location = new System.Drawing.Point(24, 130);
            this.lblPrenom.Name = "lblPrenom";
            this.lblPrenom.Size = new System.Drawing.Size(150, 32);
            this.lblPrenom.TabIndex = 5;
            this.lblPrenom.Text = "Prénom";
            this.lblPrenom.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadrePrenom
            this.cadrePrenom.Controls.Add(this.prenom);
            this.cadrePrenom.Location = new System.Drawing.Point(184, 130);
            this.cadrePrenom.Name = "cadrePrenom";
            this.cadrePrenom.Size = new System.Drawing.Size(312, 32);
            this.cadrePrenom.TabIndex = 6;
            this.cadrePrenom.BackColor = System.Drawing.Color.White;
            this.cadrePrenom.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadrePrenom.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // prenom
            this.prenom.Location = new System.Drawing.Point(5, 3);
            this.prenom.Name = "prenom";
            this.prenom.Size = new System.Drawing.Size(300, 24);
            this.prenom.TabIndex = 0;
            this.prenom.Dock = System.Windows.Forms.DockStyle.Fill;
            this.prenom.MaxLength = 80;
            // lblNaissance
            this.lblNaissance.Location = new System.Drawing.Point(24, 166);
            this.lblNaissance.Name = "lblNaissance";
            this.lblNaissance.Size = new System.Drawing.Size(150, 32);
            this.lblNaissance.TabIndex = 7;
            this.lblNaissance.Text = "Naissance";
            this.lblNaissance.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreNaissance
            this.cadreNaissance.Controls.Add(this.naissance);
            this.cadreNaissance.Location = new System.Drawing.Point(184, 166);
            this.cadreNaissance.Name = "cadreNaissance";
            this.cadreNaissance.Size = new System.Drawing.Size(312, 32);
            this.cadreNaissance.TabIndex = 8;
            this.cadreNaissance.BackColor = System.Drawing.Color.White;
            this.cadreNaissance.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreNaissance.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // naissance
            this.naissance.Location = new System.Drawing.Point(5, 3);
            this.naissance.Name = "naissance";
            this.naissance.Size = new System.Drawing.Size(300, 24);
            this.naissance.TabIndex = 0;
            this.naissance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.naissance.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.naissance.CustomFormat = "dd/MM/yyyy";
            // lblCivilite
            this.lblCivilite.Location = new System.Drawing.Point(24, 202);
            this.lblCivilite.Name = "lblCivilite";
            this.lblCivilite.Size = new System.Drawing.Size(150, 32);
            this.lblCivilite.TabIndex = 9;
            this.lblCivilite.Text = "Civilité";
            this.lblCivilite.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreCivilite
            this.cadreCivilite.Controls.Add(this.civilite);
            this.cadreCivilite.Location = new System.Drawing.Point(184, 202);
            this.cadreCivilite.Name = "cadreCivilite";
            this.cadreCivilite.Size = new System.Drawing.Size(312, 32);
            this.cadreCivilite.TabIndex = 10;
            this.cadreCivilite.BackColor = System.Drawing.Color.White;
            this.cadreCivilite.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreCivilite.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // civilite
            this.civilite.Location = new System.Drawing.Point(5, 3);
            this.civilite.Name = "civilite";
            this.civilite.Size = new System.Drawing.Size(300, 24);
            this.civilite.TabIndex = 0;
            this.civilite.Dock = System.Windows.Forms.DockStyle.Fill;
            this.civilite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.civilite.Items.AddRange(new object[] { "M", "Mme" });
            // lblLocalisation
            this.lblLocalisation.Location = new System.Drawing.Point(24, 238);
            this.lblLocalisation.Name = "lblLocalisation";
            this.lblLocalisation.Size = new System.Drawing.Size(150, 32);
            this.lblLocalisation.TabIndex = 11;
            this.lblLocalisation.Text = "Localisation";
            this.lblLocalisation.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreLocalisation
            this.cadreLocalisation.Controls.Add(this.localisation);
            this.cadreLocalisation.Location = new System.Drawing.Point(184, 238);
            this.cadreLocalisation.Name = "cadreLocalisation";
            this.cadreLocalisation.Size = new System.Drawing.Size(312, 32);
            this.cadreLocalisation.TabIndex = 12;
            this.cadreLocalisation.BackColor = System.Drawing.Color.White;
            this.cadreLocalisation.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreLocalisation.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // localisation
            this.localisation.Location = new System.Drawing.Point(5, 3);
            this.localisation.Name = "localisation";
            this.localisation.Size = new System.Drawing.Size(300, 24);
            this.localisation.TabIndex = 0;
            this.localisation.Dock = System.Windows.Forms.DockStyle.Fill;
            this.localisation.MaxLength = 80;
            // annuler
            this.annuler.Location = new System.Drawing.Point(240, 320);
            this.annuler.Name = "annuler";
            this.annuler.Size = new System.Drawing.Size(120, 32);
            this.annuler.TabIndex = 13;
            this.annuler.Text = "Annuler";
            this.annuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.annuler.UseVisualStyleBackColor = false;
            this.annuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.annuler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.annuler.BackColor = System.Drawing.Color.White;
            // enregistrer
            this.enregistrer.Location = new System.Drawing.Point(376, 320);
            this.enregistrer.Name = "enregistrer";
            this.enregistrer.Size = new System.Drawing.Size(120, 32);
            this.enregistrer.TabIndex = 14;
            this.enregistrer.Text = "Enregistrer";
            this.enregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.enregistrer.UseVisualStyleBackColor = false;
            this.enregistrer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.enregistrer.BackColor = System.Drawing.Color.FromArgb(0, 93, 187);
            this.enregistrer.ForeColor = System.Drawing.Color.White;
            // FrmEntraineur
            this.Controls.Add(this.Surface);
            this.Controls.Add(this.bandeau);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 430);
            this.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.Name = "FrmEntraineur";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ajouter — Entraîneurs";
            this.MaximizeBox = false;
            this.AcceptButton = this.enregistrer;
            this.CancelButton = this.annuler;
            this.enregistrer.Click += new System.EventHandler(this.Enregistrer);
            this.cadreLocalisation.ResumeLayout(false);
            this.cadreLocalisation.PerformLayout();
            this.cadreCivilite.ResumeLayout(false);
            this.cadreNaissance.ResumeLayout(false);
            this.cadrePrenom.ResumeLayout(false);
            this.cadrePrenom.PerformLayout();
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
        private System.Windows.Forms.Label lblPrenom;
        private System.Windows.Forms.Panel cadrePrenom;
        private System.Windows.Forms.TextBox prenom;
        private System.Windows.Forms.Label lblNaissance;
        private System.Windows.Forms.Panel cadreNaissance;
        private System.Windows.Forms.DateTimePicker naissance;
        private System.Windows.Forms.Label lblCivilite;
        private System.Windows.Forms.Panel cadreCivilite;
        private System.Windows.Forms.ComboBox civilite;
        private System.Windows.Forms.Label lblLocalisation;
        private System.Windows.Forms.Panel cadreLocalisation;
        private System.Windows.Forms.TextBox localisation;
        private System.Windows.Forms.Button annuler;
        private System.Windows.Forms.Button enregistrer;
    }
}
