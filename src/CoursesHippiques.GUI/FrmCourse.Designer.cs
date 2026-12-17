namespace CoursesHippiques.GUI
{
    partial class FrmCourse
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
            this.code = new System.Windows.Forms.TextBox();
            this.charger = new System.Windows.Forms.Button();
            this.saisie = new System.Windows.Forms.Panel();
            this.informations = new System.Windows.Forms.Label();
            this.allocations = new System.Windows.Forms.Label();
            this.separation = new System.Windows.Forms.Panel();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.libelle = new System.Windows.Forms.TextBox();
            this.lblDateCourse = new System.Windows.Forms.Label();
            this.dateCourse = new System.Windows.Forms.DateTimePicker();
            this.lblHippodrome = new System.Windows.Forms.Label();
            this.hippodrome = new System.Windows.Forms.TextBox();
            this.lblMaximum = new System.Windows.Forms.Label();
            this.maximum = new System.Windows.Forms.TextBox();
            this.lblAgeMax = new System.Windows.Forms.Label();
            this.ageMax = new System.Windows.Forms.TextBox();
            this.lblSexe = new System.Windows.Forms.Label();
            this.sexe = new System.Windows.Forms.ComboBox();
            this.rang1 = new System.Windows.Forms.Label();
            this.allocation1 = new System.Windows.Forms.TextBox();
            this.euro1 = new System.Windows.Forms.Label();
            this.rang2 = new System.Windows.Forms.Label();
            this.allocation2 = new System.Windows.Forms.TextBox();
            this.euro2 = new System.Windows.Forms.Label();
            this.rang3 = new System.Windows.Forms.Label();
            this.allocation3 = new System.Windows.Forms.TextBox();
            this.euro3 = new System.Windows.Forms.Label();
            this.rang4 = new System.Windows.Forms.Label();
            this.allocation4 = new System.Windows.Forms.TextBox();
            this.euro4 = new System.Windows.Forms.Label();
            this.rang5 = new System.Windows.Forms.Label();
            this.allocation5 = new System.Windows.Forms.TextBox();
            this.euro5 = new System.Windows.Forms.Label();
            this.aide = new System.Windows.Forms.Label();
            this.aideSommes = new System.Windows.Forms.Label();
            this.annuler = new System.Windows.Forms.Button();
            this.enregistrer = new System.Windows.Forms.Button();
            this.Surface.SuspendLayout();
            this.saisie.SuspendLayout();
            this.SuspendLayout();
            // Surface
            this.Surface.Controls.Add(this.titreFiche);
            this.Surface.Controls.Add(this.lblCode);
            this.Surface.Controls.Add(this.code);
            this.Surface.Controls.Add(this.charger);
            this.Surface.Controls.Add(this.saisie);
            this.Surface.Controls.Add(this.annuler);
            this.Surface.Controls.Add(this.enregistrer);
            this.Surface.Name = "Surface";
            this.Surface.Location = new System.Drawing.Point(0, 34);
            this.Surface.Size = new System.Drawing.Size(744, 434);
            this.Surface.TabIndex = 0;
            this.Surface.Dock = System.Windows.Forms.DockStyle.Fill;
            // bandeau
            this.bandeau.Name = "bandeau";
            this.bandeau.Location = new System.Drawing.Point(0, 0);
            this.bandeau.Size = new System.Drawing.Size(744, 34);
            this.bandeau.TabIndex = 1;
            this.bandeau.Text = "Ajouter une course";
            this.bandeau.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.bandeau.Dock = System.Windows.Forms.DockStyle.Top;
            this.bandeau.BackColor = System.Drawing.Color.FromArgb(8, 38, 79);
            this.bandeau.ForeColor = System.Drawing.Color.White;
            this.bandeau.Padding = new System.Windows.Forms.Padding(12, 0, 0, 0);
            // titreFiche
            this.titreFiche.Name = "titreFiche";
            this.titreFiche.Location = new System.Drawing.Point(24, 12);
            this.titreFiche.Size = new System.Drawing.Size(310, 38);
            this.titreFiche.TabIndex = 2;
            this.titreFiche.Text = "Nouvelle course";
            this.titreFiche.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.titreFiche.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            // lblCode
            this.lblCode.Name = "lblCode";
            this.lblCode.Location = new System.Drawing.Point(400, 16);
            this.lblCode.Size = new System.Drawing.Size(46, 28);
            this.lblCode.TabIndex = 3;
            this.lblCode.Text = "Code";
            this.lblCode.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // code
            this.code.Name = "code";
            this.code.Location = new System.Drawing.Point(452, 20);
            this.code.Size = new System.Drawing.Size(138, 25);
            this.code.TabIndex = 4;
            this.code.ReadOnly = true;
            this.code.Text = "Automatique";
            this.code.TabStop = false;
            this.code.MaxLength = 10;
            // charger
            this.charger.Name = "charger";
            this.charger.Location = new System.Drawing.Point(604, 13);
            this.charger.Size = new System.Drawing.Size(116, 34);
            this.charger.TabIndex = 5;
            this.charger.Text = "Charger";
            this.charger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.charger.BackColor = System.Drawing.Color.White;
            this.charger.ForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.charger.UseVisualStyleBackColor = false;
            this.charger.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.charger.Visible = false;
            // saisie
            this.saisie.Controls.Add(this.informations);
            this.saisie.Controls.Add(this.allocations);
            this.saisie.Controls.Add(this.separation);
            this.saisie.Controls.Add(this.lblLibelle);
            this.saisie.Controls.Add(this.libelle);
            this.saisie.Controls.Add(this.lblDateCourse);
            this.saisie.Controls.Add(this.dateCourse);
            this.saisie.Controls.Add(this.lblHippodrome);
            this.saisie.Controls.Add(this.hippodrome);
            this.saisie.Controls.Add(this.lblMaximum);
            this.saisie.Controls.Add(this.maximum);
            this.saisie.Controls.Add(this.lblAgeMax);
            this.saisie.Controls.Add(this.ageMax);
            this.saisie.Controls.Add(this.lblSexe);
            this.saisie.Controls.Add(this.sexe);
            this.saisie.Controls.Add(this.rang1);
            this.saisie.Controls.Add(this.allocation1);
            this.saisie.Controls.Add(this.euro1);
            this.saisie.Controls.Add(this.rang2);
            this.saisie.Controls.Add(this.allocation2);
            this.saisie.Controls.Add(this.euro2);
            this.saisie.Controls.Add(this.rang3);
            this.saisie.Controls.Add(this.allocation3);
            this.saisie.Controls.Add(this.euro3);
            this.saisie.Controls.Add(this.rang4);
            this.saisie.Controls.Add(this.allocation4);
            this.saisie.Controls.Add(this.euro4);
            this.saisie.Controls.Add(this.rang5);
            this.saisie.Controls.Add(this.allocation5);
            this.saisie.Controls.Add(this.euro5);
            this.saisie.Controls.Add(this.aide);
            this.saisie.Controls.Add(this.aideSommes);
            this.saisie.Name = "saisie";
            this.saisie.Location = new System.Drawing.Point(24, 64);
            this.saisie.Size = new System.Drawing.Size(696, 298);
            this.saisie.TabIndex = 6;
            // informations
            this.informations.Name = "informations";
            this.informations.Location = new System.Drawing.Point(0, 0);
            this.informations.Size = new System.Drawing.Size(360, 30);
            this.informations.TabIndex = 7;
            this.informations.Text = "Informations et conditions";
            this.informations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.informations.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            // allocations
            this.allocations.Name = "allocations";
            this.allocations.Location = new System.Drawing.Point(418, 0);
            this.allocations.Size = new System.Drawing.Size(275, 30);
            this.allocations.TabIndex = 8;
            this.allocations.Text = "Allocations par place";
            this.allocations.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.allocations.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Pixel);
            // separation
            this.separation.Name = "separation";
            this.separation.Location = new System.Drawing.Point(394, 5);
            this.separation.Size = new System.Drawing.Size(1, 277);
            this.separation.TabIndex = 9;
            this.separation.BackColor = System.Drawing.Color.FromArgb(212, 222, 236);
            // lblLibelle
            this.lblLibelle.Name = "lblLibelle";
            this.lblLibelle.Location = new System.Drawing.Point(0, 40);
            this.lblLibelle.Size = new System.Drawing.Size(114, 28);
            this.lblLibelle.TabIndex = 10;
            this.lblLibelle.Text = "Libellé";
            this.lblLibelle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // libelle
            this.libelle.Name = "libelle";
            this.libelle.Location = new System.Drawing.Point(116, 44);
            this.libelle.Size = new System.Drawing.Size(254, 24);
            this.libelle.TabIndex = 11;
            this.libelle.MaxLength = 100;
            // lblDateCourse
            this.lblDateCourse.Name = "lblDateCourse";
            this.lblDateCourse.Location = new System.Drawing.Point(0, 76);
            this.lblDateCourse.Size = new System.Drawing.Size(114, 28);
            this.lblDateCourse.TabIndex = 12;
            this.lblDateCourse.Text = "Date";
            this.lblDateCourse.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // dateCourse
            this.dateCourse.Name = "dateCourse";
            this.dateCourse.Location = new System.Drawing.Point(116, 80);
            this.dateCourse.Size = new System.Drawing.Size(254, 24);
            this.dateCourse.TabIndex = 13;
            this.dateCourse.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateCourse.CustomFormat = "dd/MM/yyyy";
            // lblHippodrome
            this.lblHippodrome.Name = "lblHippodrome";
            this.lblHippodrome.Location = new System.Drawing.Point(0, 112);
            this.lblHippodrome.Size = new System.Drawing.Size(114, 28);
            this.lblHippodrome.TabIndex = 14;
            this.lblHippodrome.Text = "Hippodrome";
            this.lblHippodrome.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // hippodrome
            this.hippodrome.Name = "hippodrome";
            this.hippodrome.Location = new System.Drawing.Point(116, 116);
            this.hippodrome.Size = new System.Drawing.Size(254, 24);
            this.hippodrome.TabIndex = 15;
            this.hippodrome.MaxLength = 100;
            // lblMaximum
            this.lblMaximum.Name = "lblMaximum";
            this.lblMaximum.Location = new System.Drawing.Point(0, 148);
            this.lblMaximum.Size = new System.Drawing.Size(114, 28);
            this.lblMaximum.TabIndex = 16;
            this.lblMaximum.Text = "Chevaux max.";
            this.lblMaximum.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // maximum
            this.maximum.Name = "maximum";
            this.maximum.Location = new System.Drawing.Point(116, 152);
            this.maximum.Size = new System.Drawing.Size(254, 24);
            this.maximum.TabIndex = 17;
            this.maximum.MaxLength = 3;
            // lblAgeMax
            this.lblAgeMax.Name = "lblAgeMax";
            this.lblAgeMax.Location = new System.Drawing.Point(0, 184);
            this.lblAgeMax.Size = new System.Drawing.Size(114, 28);
            this.lblAgeMax.TabIndex = 18;
            this.lblAgeMax.Text = "Âge max. (ans)";
            this.lblAgeMax.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // ageMax
            this.ageMax.Name = "ageMax";
            this.ageMax.Location = new System.Drawing.Point(116, 188);
            this.ageMax.Size = new System.Drawing.Size(254, 24);
            this.ageMax.TabIndex = 19;
            this.ageMax.MaxLength = 3;
            // lblSexe
            this.lblSexe.Name = "lblSexe";
            this.lblSexe.Location = new System.Drawing.Point(0, 220);
            this.lblSexe.Size = new System.Drawing.Size(114, 28);
            this.lblSexe.TabIndex = 20;
            this.lblSexe.Text = "Sexe autorisé";
            this.lblSexe.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // sexe
            this.sexe.Name = "sexe";
            this.sexe.Location = new System.Drawing.Point(116, 224);
            this.sexe.Size = new System.Drawing.Size(254, 24);
            this.sexe.TabIndex = 21;
            this.sexe.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            // rang1
            this.rang1.Name = "rang1";
            this.rang1.Location = new System.Drawing.Point(418, 40);
            this.rang1.Size = new System.Drawing.Size(84, 28);
            this.rang1.TabIndex = 22;
            this.rang1.Text = "1re place";
            this.rang1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // allocation1
            this.allocation1.Name = "allocation1";
            this.allocation1.Location = new System.Drawing.Point(504, 44);
            this.allocation1.Size = new System.Drawing.Size(163, 24);
            this.allocation1.TabIndex = 23;
            this.allocation1.Text = "0,00";
            this.allocation1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.allocation1.MaxLength = 13;
            // euro1
            this.euro1.Name = "euro1";
            this.euro1.Location = new System.Drawing.Point(675, 40);
            this.euro1.Size = new System.Drawing.Size(20, 28);
            this.euro1.TabIndex = 24;
            this.euro1.Text = "€";
            this.euro1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // rang2
            this.rang2.Name = "rang2";
            this.rang2.Location = new System.Drawing.Point(418, 76);
            this.rang2.Size = new System.Drawing.Size(84, 28);
            this.rang2.TabIndex = 25;
            this.rang2.Text = "2e place";
            this.rang2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // allocation2
            this.allocation2.Name = "allocation2";
            this.allocation2.Location = new System.Drawing.Point(504, 80);
            this.allocation2.Size = new System.Drawing.Size(163, 24);
            this.allocation2.TabIndex = 26;
            this.allocation2.Text = "0,00";
            this.allocation2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.allocation2.MaxLength = 13;
            // euro2
            this.euro2.Name = "euro2";
            this.euro2.Location = new System.Drawing.Point(675, 76);
            this.euro2.Size = new System.Drawing.Size(20, 28);
            this.euro2.TabIndex = 27;
            this.euro2.Text = "€";
            this.euro2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // rang3
            this.rang3.Name = "rang3";
            this.rang3.Location = new System.Drawing.Point(418, 112);
            this.rang3.Size = new System.Drawing.Size(84, 28);
            this.rang3.TabIndex = 28;
            this.rang3.Text = "3e place";
            this.rang3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // allocation3
            this.allocation3.Name = "allocation3";
            this.allocation3.Location = new System.Drawing.Point(504, 116);
            this.allocation3.Size = new System.Drawing.Size(163, 24);
            this.allocation3.TabIndex = 29;
            this.allocation3.Text = "0,00";
            this.allocation3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.allocation3.MaxLength = 13;
            // euro3
            this.euro3.Name = "euro3";
            this.euro3.Location = new System.Drawing.Point(675, 112);
            this.euro3.Size = new System.Drawing.Size(20, 28);
            this.euro3.TabIndex = 30;
            this.euro3.Text = "€";
            this.euro3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // rang4
            this.rang4.Name = "rang4";
            this.rang4.Location = new System.Drawing.Point(418, 148);
            this.rang4.Size = new System.Drawing.Size(84, 28);
            this.rang4.TabIndex = 31;
            this.rang4.Text = "4e place";
            this.rang4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // allocation4
            this.allocation4.Name = "allocation4";
            this.allocation4.Location = new System.Drawing.Point(504, 152);
            this.allocation4.Size = new System.Drawing.Size(163, 24);
            this.allocation4.TabIndex = 32;
            this.allocation4.Text = "0,00";
            this.allocation4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.allocation4.MaxLength = 13;
            // euro4
            this.euro4.Name = "euro4";
            this.euro4.Location = new System.Drawing.Point(675, 148);
            this.euro4.Size = new System.Drawing.Size(20, 28);
            this.euro4.TabIndex = 33;
            this.euro4.Text = "€";
            this.euro4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // rang5
            this.rang5.Name = "rang5";
            this.rang5.Location = new System.Drawing.Point(418, 184);
            this.rang5.Size = new System.Drawing.Size(84, 28);
            this.rang5.TabIndex = 34;
            this.rang5.Text = "5e place";
            this.rang5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // allocation5
            this.allocation5.Name = "allocation5";
            this.allocation5.Location = new System.Drawing.Point(504, 188);
            this.allocation5.Size = new System.Drawing.Size(163, 24);
            this.allocation5.TabIndex = 35;
            this.allocation5.Text = "0,00";
            this.allocation5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.allocation5.MaxLength = 13;
            // euro5
            this.euro5.Name = "euro5";
            this.euro5.Location = new System.Drawing.Point(675, 184);
            this.euro5.Size = new System.Drawing.Size(20, 28);
            this.euro5.TabIndex = 36;
            this.euro5.Text = "€";
            this.euro5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // aide
            this.aide.Name = "aide";
            this.aide.Location = new System.Drawing.Point(0, 258);
            this.aide.Size = new System.Drawing.Size(390, 28);
            this.aide.TabIndex = 37;
            this.aide.Text = "Laisse les limites vides pour ne pas imposer de maximum.";
            this.aide.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.aide.ForeColor = System.Drawing.Color.FromArgb(97, 114, 138);
            // aideSommes
            this.aideSommes.Name = "aideSommes";
            this.aideSommes.Location = new System.Drawing.Point(418, 224);
            this.aideSommes.Size = new System.Drawing.Size(276, 28);
            this.aideSommes.TabIndex = 38;
            this.aideSommes.Text = "Montants en euros, centimes compris.";
            this.aideSommes.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.aideSommes.ForeColor = System.Drawing.Color.FromArgb(97, 114, 138);
            // annuler
            this.annuler.Name = "annuler";
            this.annuler.Location = new System.Drawing.Point(464, 378);
            this.annuler.Size = new System.Drawing.Size(120, 34);
            this.annuler.TabIndex = 39;
            this.annuler.Text = "Annuler";
            this.annuler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.annuler.BackColor = System.Drawing.Color.White;
            this.annuler.ForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.annuler.UseVisualStyleBackColor = false;
            this.annuler.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.annuler.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            // enregistrer
            this.enregistrer.Name = "enregistrer";
            this.enregistrer.Location = new System.Drawing.Point(600, 378);
            this.enregistrer.Size = new System.Drawing.Size(120, 34);
            this.enregistrer.TabIndex = 40;
            this.enregistrer.Text = "Enregistrer";
            this.enregistrer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.enregistrer.BackColor = System.Drawing.Color.FromArgb(0, 93, 187);
            this.enregistrer.ForeColor = System.Drawing.Color.White;
            this.enregistrer.UseVisualStyleBackColor = false;
            this.enregistrer.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(212, 222, 236);
            this.sexe.Items.AddRange(new object[] { "Sans condition", "Mâle", "Femelle", "Les deux" });
            this.charger.Click += new System.EventHandler(this.Charger);
            this.enregistrer.Click += new System.EventHandler(this.Enregistrer);
            // FrmCourse
            this.Controls.Add(this.Surface);
            this.Controls.Add(this.bandeau);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(744, 468);
            this.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Pixel);
            this.ForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.Name = "FrmCourse";
            this.Text = "Ajouter une course";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.AcceptButton = this.enregistrer;
            this.CancelButton = this.annuler;
            this.saisie.ResumeLayout(false);
            this.saisie.PerformLayout();
            this.Surface.ResumeLayout(false);
            this.Surface.PerformLayout();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Panel Surface;
        private System.Windows.Forms.Label bandeau;
        private System.Windows.Forms.Label titreFiche;
        private System.Windows.Forms.Label lblCode;
        private System.Windows.Forms.TextBox code;
        private System.Windows.Forms.Button charger;
        private System.Windows.Forms.Panel saisie;
        private System.Windows.Forms.Label informations;
        private System.Windows.Forms.Label allocations;
        private System.Windows.Forms.Panel separation;
        private System.Windows.Forms.Label lblLibelle;
        private System.Windows.Forms.TextBox libelle;
        private System.Windows.Forms.Label lblDateCourse;
        private System.Windows.Forms.DateTimePicker dateCourse;
        private System.Windows.Forms.Label lblHippodrome;
        private System.Windows.Forms.TextBox hippodrome;
        private System.Windows.Forms.Label lblMaximum;
        private System.Windows.Forms.TextBox maximum;
        private System.Windows.Forms.Label lblAgeMax;
        private System.Windows.Forms.TextBox ageMax;
        private System.Windows.Forms.Label lblSexe;
        private System.Windows.Forms.ComboBox sexe;
        private System.Windows.Forms.Label rang1;
        private System.Windows.Forms.TextBox allocation1;
        private System.Windows.Forms.Label euro1;
        private System.Windows.Forms.Label rang2;
        private System.Windows.Forms.TextBox allocation2;
        private System.Windows.Forms.Label euro2;
        private System.Windows.Forms.Label rang3;
        private System.Windows.Forms.TextBox allocation3;
        private System.Windows.Forms.Label euro3;
        private System.Windows.Forms.Label rang4;
        private System.Windows.Forms.TextBox allocation4;
        private System.Windows.Forms.Label euro4;
        private System.Windows.Forms.Label rang5;
        private System.Windows.Forms.TextBox allocation5;
        private System.Windows.Forms.Label euro5;
        private System.Windows.Forms.Label aide;
        private System.Windows.Forms.Label aideSommes;
        private System.Windows.Forms.Button annuler;
        private System.Windows.Forms.Button enregistrer;
    }
}
