namespace CoursesHippiques.GUI
{
    partial class FrmConnexion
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
            this.logoFranceGalop = new System.Windows.Forms.Label();
            this.titreFranceGalop = new System.Windows.Forms.Label();
            this.sousTitre = new System.Windows.Forms.Label();
            this.carteConnexion = new System.Windows.Forms.Panel();
            this.lblConnexion = new System.Windows.Forms.Label();
            this.lblIdentifiant = new System.Windows.Forms.Label();
            this.cadreTxtIdentifiant = new System.Windows.Forms.Panel();
            this.txtIdentifiant = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.cadreTxtMotDePasse = new System.Windows.Forms.Panel();
            this.txtMotDePasse = new System.Windows.Forms.TextBox();
            this.lblMessage = new System.Windows.Forms.Label();
            this.btnConnexion = new System.Windows.Forms.Button();
            this.piedConnexion = new System.Windows.Forms.Label();
            this.Surface.SuspendLayout();
            this.carteConnexion.SuspendLayout();
            this.cadreTxtIdentifiant.SuspendLayout();
            this.cadreTxtMotDePasse.SuspendLayout();
            this.SuspendLayout();
            // Surface
            this.Surface.Controls.Add(this.logoFranceGalop);
            this.Surface.Controls.Add(this.titreFranceGalop);
            this.Surface.Controls.Add(this.sousTitre);
            this.Surface.Controls.Add(this.carteConnexion);
            this.Surface.Controls.Add(this.piedConnexion);
            this.Surface.Location = new System.Drawing.Point(0, 34);
            this.Surface.Name = "Surface";
            this.Surface.Size = new System.Drawing.Size(1280, 606);
            this.Surface.TabIndex = 0;
            this.Surface.Dock = System.Windows.Forms.DockStyle.Fill;
            // bandeau
            this.bandeau.Location = new System.Drawing.Point(0, 0);
            this.bandeau.Name = "bandeau";
            this.bandeau.Size = new System.Drawing.Size(1280, 34);
            this.bandeau.TabIndex = 1;
            this.bandeau.Text = "France Galop — Connexion";
            this.bandeau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bandeau.BackColor = System.Drawing.Color.FromArgb(8, 38, 79);
            this.bandeau.ForeColor = System.Drawing.Color.White;
            this.bandeau.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeau.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            // logoFranceGalop
            this.logoFranceGalop.Location = new System.Drawing.Point(590, 25);
            this.logoFranceGalop.Name = "logoFranceGalop";
            this.logoFranceGalop.Size = new System.Drawing.Size(100, 70);
            this.logoFranceGalop.TabIndex = 0;
            this.logoFranceGalop.Text = "♞";
            this.logoFranceGalop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.logoFranceGalop.Font = new System.Drawing.Font("Segoe UI Symbol", 48F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.logoFranceGalop.ForeColor = System.Drawing.Color.FromArgb(8, 38, 79);
            this.logoFranceGalop.Anchor = System.Windows.Forms.AnchorStyles.None;
            // titreFranceGalop
            this.titreFranceGalop.Location = new System.Drawing.Point(390, 88);
            this.titreFranceGalop.Name = "titreFranceGalop";
            this.titreFranceGalop.Size = new System.Drawing.Size(500, 40);
            this.titreFranceGalop.TabIndex = 1;
            this.titreFranceGalop.Text = "FRANCE GALOP";
            this.titreFranceGalop.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.titreFranceGalop.ForeColor = System.Drawing.Color.FromArgb(8, 38, 79);
            this.titreFranceGalop.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.titreFranceGalop.Font = new System.Drawing.Font("Segoe UI", 30F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            // sousTitre
            this.sousTitre.Location = new System.Drawing.Point(340, 135);
            this.sousTitre.Name = "sousTitre";
            this.sousTitre.Size = new System.Drawing.Size(600, 26);
            this.sousTitre.TabIndex = 2;
            this.sousTitre.Text = "Application de gestion des courses hippiques";
            this.sousTitre.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.sousTitre.ForeColor = System.Drawing.Color.FromArgb(97, 114, 138);
            this.sousTitre.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.sousTitre.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            // carteConnexion
            this.carteConnexion.Controls.Add(this.lblConnexion);
            this.carteConnexion.Controls.Add(this.lblIdentifiant);
            this.carteConnexion.Controls.Add(this.cadreTxtIdentifiant);
            this.carteConnexion.Controls.Add(this.lblMotDePasse);
            this.carteConnexion.Controls.Add(this.cadreTxtMotDePasse);
            this.carteConnexion.Controls.Add(this.lblMessage);
            this.carteConnexion.Controls.Add(this.btnConnexion);
            this.carteConnexion.Location = new System.Drawing.Point(388, 196);
            this.carteConnexion.Name = "carteConnexion";
            this.carteConnexion.Size = new System.Drawing.Size(504, 274);
            this.carteConnexion.TabIndex = 3;
            this.carteConnexion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.carteConnexion.BackColor = System.Drawing.Color.FromArgb(242, 245, 248);
            this.carteConnexion.Anchor = System.Windows.Forms.AnchorStyles.None;
            // lblConnexion
            this.lblConnexion.Location = new System.Drawing.Point(28, 20);
            this.lblConnexion.Name = "lblConnexion";
            this.lblConnexion.Size = new System.Drawing.Size(400, 32);
            this.lblConnexion.TabIndex = 0;
            this.lblConnexion.Text = "Connexion";
            this.lblConnexion.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblConnexion.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            // lblIdentifiant
            this.lblIdentifiant.Location = new System.Drawing.Point(28, 72);
            this.lblIdentifiant.Name = "lblIdentifiant";
            this.lblIdentifiant.Size = new System.Drawing.Size(125, 32);
            this.lblIdentifiant.TabIndex = 1;
            this.lblIdentifiant.Text = "Identifiant";
            this.lblIdentifiant.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreTxtIdentifiant
            this.cadreTxtIdentifiant.Controls.Add(this.txtIdentifiant);
            this.cadreTxtIdentifiant.Location = new System.Drawing.Point(164, 72);
            this.cadreTxtIdentifiant.Name = "cadreTxtIdentifiant";
            this.cadreTxtIdentifiant.Size = new System.Drawing.Size(312, 32);
            this.cadreTxtIdentifiant.TabIndex = 2;
            this.cadreTxtIdentifiant.BackColor = System.Drawing.Color.White;
            this.cadreTxtIdentifiant.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreTxtIdentifiant.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // txtIdentifiant
            this.txtIdentifiant.Location = new System.Drawing.Point(5, 3);
            this.txtIdentifiant.Name = "txtIdentifiant";
            this.txtIdentifiant.Size = new System.Drawing.Size(300, 24);
            this.txtIdentifiant.TabIndex = 0;
            this.txtIdentifiant.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtIdentifiant.MaxLength = 80;
            // lblMotDePasse
            this.lblMotDePasse.Location = new System.Drawing.Point(28, 116);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(125, 32);
            this.lblMotDePasse.TabIndex = 3;
            this.lblMotDePasse.Text = "Mot de passe";
            this.lblMotDePasse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // cadreTxtMotDePasse
            this.cadreTxtMotDePasse.Controls.Add(this.txtMotDePasse);
            this.cadreTxtMotDePasse.Location = new System.Drawing.Point(164, 116);
            this.cadreTxtMotDePasse.Name = "cadreTxtMotDePasse";
            this.cadreTxtMotDePasse.Size = new System.Drawing.Size(312, 32);
            this.cadreTxtMotDePasse.TabIndex = 4;
            this.cadreTxtMotDePasse.BackColor = System.Drawing.Color.White;
            this.cadreTxtMotDePasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.cadreTxtMotDePasse.Padding = new System.Windows.Forms.Padding(5, 3, 5, 3);
            // txtMotDePasse
            this.txtMotDePasse.Location = new System.Drawing.Point(5, 3);
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new System.Drawing.Size(300, 24);
            this.txtMotDePasse.TabIndex = 0;
            this.txtMotDePasse.Dock = System.Windows.Forms.DockStyle.Fill;
            this.txtMotDePasse.UseSystemPasswordChar = true;
            // lblMessage
            this.lblMessage.Location = new System.Drawing.Point(28, 162);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(448, 32);
            this.lblMessage.TabIndex = 5;
            this.lblMessage.Text = "";
            this.lblMessage.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblMessage.ForeColor = System.Drawing.Color.DarkRed;
            this.lblMessage.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            // btnConnexion
            this.btnConnexion.Location = new System.Drawing.Point(164, 210);
            this.btnConnexion.Name = "btnConnexion";
            this.btnConnexion.Size = new System.Drawing.Size(120, 32);
            this.btnConnexion.TabIndex = 6;
            this.btnConnexion.Text = "Se connecter";
            this.btnConnexion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConnexion.UseVisualStyleBackColor = false;
            this.btnConnexion.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.btnConnexion.BackColor = System.Drawing.Color.FromArgb(0, 93, 187);
            this.btnConnexion.ForeColor = System.Drawing.Color.White;
            // piedConnexion
            this.piedConnexion.Location = new System.Drawing.Point(290, 490);
            this.piedConnexion.Name = "piedConnexion";
            this.piedConnexion.Size = new System.Drawing.Size(700, 28);
            this.piedConnexion.TabIndex = 4;
            this.piedConnexion.Text = "Gestion des chevaux, des courses et des engagements";
            this.piedConnexion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.piedConnexion.ForeColor = System.Drawing.Color.FromArgb(97, 114, 138);
            this.piedConnexion.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.piedConnexion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            // FrmConnexion
            this.Controls.Add(this.Surface);
            this.Controls.Add(this.bandeau);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1280, 640);
            this.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.Name = "FrmConnexion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "France Galop — Connexion";
            this.MinimumSize = new System.Drawing.Size(900, 600);
            this.AcceptButton = this.btnConnexion;
            this.btnConnexion.Click += new System.EventHandler(this.SeConnecter);
            this.cadreTxtMotDePasse.ResumeLayout(false);
            this.cadreTxtMotDePasse.PerformLayout();
            this.cadreTxtIdentifiant.ResumeLayout(false);
            this.cadreTxtIdentifiant.PerformLayout();
            this.carteConnexion.ResumeLayout(false);
            this.Surface.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel Surface;
        private System.Windows.Forms.Label bandeau;
        private System.Windows.Forms.Label logoFranceGalop;
        private System.Windows.Forms.Label titreFranceGalop;
        private System.Windows.Forms.Label sousTitre;
        private System.Windows.Forms.Panel carteConnexion;
        private System.Windows.Forms.Label lblConnexion;
        private System.Windows.Forms.Label lblIdentifiant;
        private System.Windows.Forms.Panel cadreTxtIdentifiant;
        private System.Windows.Forms.TextBox txtIdentifiant;
        private System.Windows.Forms.Label lblMotDePasse;
        private System.Windows.Forms.Panel cadreTxtMotDePasse;
        private System.Windows.Forms.TextBox txtMotDePasse;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Button btnConnexion;
        private System.Windows.Forms.Label piedConnexion;
    }
}
