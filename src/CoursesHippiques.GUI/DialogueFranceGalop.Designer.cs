namespace CoursesHippiques.GUI
{
    partial class DialogueFranceGalop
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
            this.texte = new System.Windows.Forms.Label();
            this.confirmer = new System.Windows.Forms.Button();
            this.annuler = new System.Windows.Forms.Button();
            this.Surface.SuspendLayout();
            this.SuspendLayout();
            // Surface
            this.Surface.Controls.Add(this.texte);
            this.Surface.Controls.Add(this.confirmer);
            this.Surface.Controls.Add(this.annuler);
            this.Surface.Location = new System.Drawing.Point(0, 34);
            this.Surface.Name = "Surface";
            this.Surface.Size = new System.Drawing.Size(520, 166);
            this.Surface.TabIndex = 0;
            this.Surface.Dock = System.Windows.Forms.DockStyle.Fill;
            // bandeau
            this.bandeau.Location = new System.Drawing.Point(0, 0);
            this.bandeau.Name = "bandeau";
            this.bandeau.Size = new System.Drawing.Size(520, 34);
            this.bandeau.TabIndex = 1;
            this.bandeau.Text = "Confirmation";
            this.bandeau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bandeau.BackColor = System.Drawing.Color.FromArgb(8, 38, 79);
            this.bandeau.ForeColor = System.Drawing.Color.White;
            this.bandeau.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeau.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            // texte
            this.texte.Location = new System.Drawing.Point(24, 20);
            this.texte.Name = "texte";
            this.texte.Size = new System.Drawing.Size(472, 85);
            this.texte.TabIndex = 0;
            this.texte.Text = "Message";
            this.texte.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // confirmer
            this.confirmer.Location = new System.Drawing.Point(376, 132);
            this.confirmer.Name = "confirmer";
            this.confirmer.Size = new System.Drawing.Size(120, 32);
            this.confirmer.TabIndex = 1;
            this.confirmer.Text = "Confirmer";
            this.confirmer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.confirmer.UseVisualStyleBackColor = false;
            this.confirmer.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.confirmer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.confirmer.BackColor = System.Drawing.Color.FromArgb(0, 93, 187);
            this.confirmer.ForeColor = System.Drawing.Color.White;
            // annuler
            this.annuler.Location = new System.Drawing.Point(240, 132);
            this.annuler.Name = "annuler";
            this.annuler.Size = new System.Drawing.Size(120, 32);
            this.annuler.TabIndex = 2;
            this.annuler.Text = "Annuler";
            this.annuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.annuler.UseVisualStyleBackColor = false;
            this.annuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.annuler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.annuler.BackColor = System.Drawing.Color.White;
            // DialogueFranceGalop
            this.Controls.Add(this.Surface);
            this.Controls.Add(this.bandeau);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(520, 200);
            this.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.Name = "DialogueFranceGalop";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Confirmation";
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.annuler;
            this.CancelButton = this.annuler;
            this.Surface.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel Surface;
        private System.Windows.Forms.Label bandeau;
        private System.Windows.Forms.Label texte;
        private System.Windows.Forms.Button confirmer;
        private System.Windows.Forms.Button annuler;
    }
}
