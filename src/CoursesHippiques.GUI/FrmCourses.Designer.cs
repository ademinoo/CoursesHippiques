namespace CoursesHippiques.GUI
{
    partial class FrmCourses
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.titre = new System.Windows.Forms.Label();
            this.compteur = new System.Windows.Forms.Label();
            this.grilleCourses = new System.Windows.Forms.DataGridView();
            this.actualiser = new System.Windows.Forms.Button();
            this.fermer = new System.Windows.Forms.Button();
            this.code = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.libelle = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.date = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.hippodrome = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nbMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.ageMax = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sexe = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.allocation1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.allocation2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.allocation3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.allocation4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.allocation5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.arrivee = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.grilleCourses)).BeginInit();
            this.SuspendLayout();
            this.titre.Text = "Liste des courses";
            this.titre.Location = new System.Drawing.Point(24, 18);
            this.titre.Size = new System.Drawing.Size(400, 40);
            this.titre.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.compteur.Text = "Chargement...";
            this.compteur.Location = new System.Drawing.Point(24, 66);
            this.compteur.Size = new System.Drawing.Size(450, 24);
            this.grilleCourses.Name = "grilleCourses";
            this.grilleCourses.Location = new System.Drawing.Point(24, 100);
            this.grilleCourses.Size = new System.Drawing.Size(1052, 410);
            this.grilleCourses.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            this.grilleCourses.AllowUserToAddRows = false;
            this.grilleCourses.AllowUserToDeleteRows = false;
            this.grilleCourses.ReadOnly = true;
            this.grilleCourses.MultiSelect = false;
            this.grilleCourses.RowHeadersVisible = false;
            this.grilleCourses.AutoGenerateColumns = false;
            this.grilleCourses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.grilleCourses.BackgroundColor = System.Drawing.Color.White;
            this.grilleCourses.EnableHeadersVisualStyles = false;
            this.grilleCourses.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(238, 241, 245);
            this.grilleCourses.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.FromArgb(201, 224, 255);
            this.grilleCourses.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.code.Name = "code";
            this.code.HeaderText = "Code";
            this.code.Width = 60;
            this.code.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.code);
            this.libelle.Name = "libelle";
            this.libelle.HeaderText = "Libellé";
            this.libelle.Width = 220;
            this.libelle.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.libelle);
            this.date.Name = "date";
            this.date.HeaderText = "Date";
            this.date.Width = 100;
            this.date.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.date);
            this.hippodrome.Name = "hippodrome";
            this.hippodrome.HeaderText = "Hippodrome";
            this.hippodrome.Width = 160;
            this.hippodrome.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.hippodrome);
            this.nbMax.Name = "nbMax";
            this.nbMax.HeaderText = "Chevaux max.";
            this.nbMax.Width = 100;
            this.nbMax.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.nbMax);
            this.ageMax.Name = "ageMax";
            this.ageMax.HeaderText = "Âge max.";
            this.ageMax.Width = 80;
            this.ageMax.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.ageMax);
            this.sexe.Name = "sexe";
            this.sexe.HeaderText = "Sexe";
            this.sexe.Width = 100;
            this.sexe.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.sexe);
            this.allocation1.Name = "allocation1";
            this.allocation1.HeaderText = "Allocation 1 (€)";
            this.allocation1.Width = 120;
            this.allocation1.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.allocation1);
            this.allocation2.Name = "allocation2";
            this.allocation2.HeaderText = "Allocation 2 (€)";
            this.allocation2.Width = 120;
            this.allocation2.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.allocation2);
            this.allocation3.Name = "allocation3";
            this.allocation3.HeaderText = "Allocation 3 (€)";
            this.allocation3.Width = 120;
            this.allocation3.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.allocation3);
            this.allocation4.Name = "allocation4";
            this.allocation4.HeaderText = "Allocation 4 (€)";
            this.allocation4.Width = 120;
            this.allocation4.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.allocation4);
            this.allocation5.Name = "allocation5";
            this.allocation5.HeaderText = "Allocation 5 (€)";
            this.allocation5.Width = 120;
            this.allocation5.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.allocation5);
            this.arrivee.Name = "arrivee";
            this.arrivee.HeaderText = "Arrivée définitive";
            this.arrivee.Width = 130;
            this.arrivee.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            this.grilleCourses.Columns.Add(this.arrivee);
            this.actualiser.Text = "Actualiser";
            this.actualiser.Location = new System.Drawing.Point(816, 534);
            this.actualiser.Size = new System.Drawing.Size(120, 34);
            this.actualiser.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.actualiser.Click += new System.EventHandler(this.Actualiser_Click);
            this.fermer.Text = "Fermer";
            this.fermer.Location = new System.Drawing.Point(956, 534);
            this.fermer.Size = new System.Drawing.Size(120, 34);
            this.fermer.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right;
            this.fermer.Click += new System.EventHandler(this.Fermer_Click);
            this.fermer.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.CancelButton = this.fermer;
            this.ClientSize = new System.Drawing.Size(1100, 590);
            this.MinimumSize = new System.Drawing.Size(900, 450);
            this.BackColor = System.Drawing.Color.White;
            this.ForeColor = System.Drawing.Color.FromArgb(20, 36, 65);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "France Galop - Courses";
            this.Controls.Add(this.titre);
            this.Controls.Add(this.compteur);
            this.Controls.Add(this.grilleCourses);
            this.Controls.Add(this.actualiser);
            this.Controls.Add(this.fermer);
            this.Shown += new System.EventHandler(this.Courses_Affiche);
            ((System.ComponentModel.ISupportInitialize)(this.grilleCourses)).EndInit();
            this.ResumeLayout(false);
        }

        private System.Windows.Forms.Label titre;
        private System.Windows.Forms.Label compteur;
        private System.Windows.Forms.DataGridView grilleCourses;
        private System.Windows.Forms.Button actualiser;
        private System.Windows.Forms.Button fermer;
        private System.Windows.Forms.DataGridViewTextBoxColumn code;
        private System.Windows.Forms.DataGridViewTextBoxColumn libelle;
        private System.Windows.Forms.DataGridViewTextBoxColumn date;
        private System.Windows.Forms.DataGridViewTextBoxColumn hippodrome;
        private System.Windows.Forms.DataGridViewTextBoxColumn nbMax;
        private System.Windows.Forms.DataGridViewTextBoxColumn ageMax;
        private System.Windows.Forms.DataGridViewTextBoxColumn sexe;
        private System.Windows.Forms.DataGridViewTextBoxColumn allocation1;
        private System.Windows.Forms.DataGridViewTextBoxColumn allocation2;
        private System.Windows.Forms.DataGridViewTextBoxColumn allocation3;
        private System.Windows.Forms.DataGridViewTextBoxColumn allocation4;
        private System.Windows.Forms.DataGridViewTextBoxColumn allocation5;
        private System.Windows.Forms.DataGridViewTextBoxColumn arrivee;
    }
}
