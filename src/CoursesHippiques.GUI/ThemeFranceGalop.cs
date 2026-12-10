using System.Drawing;
using System.Windows.Forms;

namespace CoursesHippiques.GUI
{
    // Controles Windows Forms standards ; aucune methode de dessin ou API Windows.
    internal static class ThemeFranceGalop
    {
        internal static readonly Color Marine = Color.FromArgb(8, 38, 79);
        internal static readonly Color Texte = Color.FromArgb(20, 36, 65);
        internal static readonly Color Secondaire = Color.FromArgb(97, 114, 138);
        internal static readonly Color Panneau = Color.FromArgb(242, 245, 248);
        internal static readonly Color Bordure = Color.FromArgb(212, 222, 236);
        internal static readonly Color Bleu = Color.FromArgb(0, 93, 187);
        internal static readonly Color Selection = Color.FromArgb(201, 224, 255);
        internal static readonly Color Entete = Color.FromArgb(238, 241, 245);

        // REPERE A87 - COMMUN - Prépare une police standard, sans traitement métier.
        internal static Font Police(float taille = 13, bool gras = false)
        {
            FontStyle style = FontStyle.Regular;
            if (gras)
                style = FontStyle.Bold;
            return new Font("Segoe UI", taille, style, GraphicsUnit.Pixel);
        }

        // REPERE A88 - COMMUN - Prépare un Label avec texte, position, dimensions et police.
        internal static Label Libelle(string texte, int x, int y, int largeur, int hauteur = 24, float taille = 13, bool gras = false)
        {
            Label label = new Label();
            label.Text = texte;
            label.Location = new Point(x, y);
            label.Size = new Size(largeur, hauteur);
            label.Font = Police(taille, gras);
            label.ForeColor = Texte;
            label.TextAlign = ContentAlignment.MiddleLeft;
            return label;
        }

        // REPERE A89 - COMMUN - Prépare un Button ; principal choisit sa couleur.
        internal static Button Bouton(string texte, bool principal = false)
        {
            Button bouton = new Button();
            bouton.Text = texte;
            bouton.Size = new Size(120, 32);
            bouton.Font = Police();
            bouton.FlatStyle = FlatStyle.Flat;
            bouton.FlatAppearance.BorderColor = Bordure;
            bouton.BackColor = Color.White;
            bouton.ForeColor = Texte;
            if (principal)
            {
                bouton.BackColor = Bleu;
                bouton.ForeColor = Color.White;
            }
            return bouton;
        }

        // REPERE A90 - COMMUN - Place un contrôle dans un Panel avec une bordure et une marge.
        internal static Panel Encadrer(Control controle, int x, int y, int largeur = 312, int hauteur = 32, bool grise = false)
        {
            Panel cadre = new Panel();
            cadre.Location = new Point(x, y);
            cadre.Size = new Size(largeur, hauteur);
            cadre.BorderStyle = BorderStyle.FixedSingle;
            cadre.Padding = new Padding(5, 3, 5, 3);
            cadre.BackColor = Color.White;
            if (grise)
                cadre.BackColor = Panneau;
            controle.Dock = DockStyle.Fill;
            controle.Font = Police();
            cadre.Controls.Add(controle);
            return cadre;
        }

        // REPERE A91 - COMMUN - Configure une grille en lecture seule, sans colonnes automatiques.
        internal static DataGridView Grille()
        {
            DataGridView grille = new DataGridView();
            grille.ReadOnly = true;
            grille.AutoGenerateColumns = false;
            grille.AllowUserToAddRows = false;
            grille.AllowUserToDeleteRows = false;
            grille.MultiSelect = false;
            grille.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grille.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grille.RowHeadersVisible = false;
            grille.BackgroundColor = Color.White;
            grille.BorderStyle = BorderStyle.None;
            grille.Font = Police();
            grille.EnableHeadersVisualStyles = false;
            grille.ColumnHeadersDefaultCellStyle.BackColor = Entete;
            grille.DefaultCellStyle.SelectionBackColor = Selection;
            grille.DefaultCellStyle.SelectionForeColor = Texte;
            return grille;
        }

        // REPERE A92 - COMMUN - DataPropertyName relie la colonne à une propriété du BO.
        internal static void Colonne(DataGridView grille, string propriete, string titre, float poids = 100)
        {
            DataGridViewTextBoxColumn colonne = new DataGridViewTextBoxColumn();
            colonne.DataPropertyName = propriete;
            colonne.HeaderText = titre;
            colonne.FillWeight = poids;
            colonne.SortMode = DataGridViewColumnSortMode.NotSortable;
            grille.Columns.Add(colonne);
        }
    }

    // REPERE A93 - COMMUN - Classe de base des fenêtres : surface blanche et bandeau marine.
    // Les formulaires héritent de ces éléments ; aucune requête SQL ici.
    public class FrmFranceGalop : Form
    {
        protected Panel Surface;
        private Label bandeau;

        public FrmFranceGalop()
        {
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            ForeColor = ThemeFranceGalop.Texte;
            Font = ThemeFranceGalop.Police();
            AutoScaleMode = AutoScaleMode.None;
            Surface = new Panel();
            Surface.Dock = DockStyle.Fill;
            Surface.BackColor = Color.White;
            Controls.Add(Surface);
            bandeau = new Label();
            bandeau.Dock = DockStyle.Top;
            bandeau.Height = 34;
            bandeau.BackColor = ThemeFranceGalop.Marine;
            bandeau.ForeColor = Color.White;
            bandeau.TextAlign = ContentAlignment.MiddleLeft;
            bandeau.Padding = new Padding(12, 0, 0, 0);
            Controls.Add(bandeau);
        }

        protected void Titrer(string ecran, bool marque = true)
        {
            Text = ecran;
            if (marque)
                Text = "France Galop — " + ecran;
            bandeau.Text = Text;
        }
    }

    // REPERE A94 - COMMUN - Petite fenêtre de confirmation/information avec des contrôles standards.
    // Pour une confirmation, Entrée et Échap sont associés à Annuler par défaut.
    internal class DialogueFranceGalop : FrmFranceGalop
    {
        internal DialogueFranceGalop(string titre, string message, bool confirmation, bool erreur = false)
        {
            Titrer(titre, false);
            ClientSize = new Size(520, 200);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Label texte = ThemeFranceGalop.Libelle(message, 24, 20, 472, 85);
            Surface.Controls.Add(texte);
            Button confirmer = ThemeFranceGalop.Bouton("Fermer", true);
            confirmer.Location = new Point(376, 132);
            confirmer.DialogResult = DialogResult.OK;
            Surface.Controls.Add(confirmer);
            AcceptButton = confirmer;
            CancelButton = confirmer;
            if (confirmation)
            {
                confirmer.Text = "Confirmer";
                Button annuler = ThemeFranceGalop.Bouton("Annuler");
                annuler.Location = new Point(240, 132);
                annuler.DialogResult = DialogResult.Cancel;
                Surface.Controls.Add(annuler);
                AcceptButton = annuler;
                CancelButton = annuler;
            }
        }

        internal static bool Confirmer(IWin32Window parent, string titre, string message)
        {
            using (DialogueFranceGalop dialogue = new DialogueFranceGalop(titre, message, true))
            {
                return dialogue.ShowDialog(parent) == DialogResult.OK;
            }
        }

        internal static void Informer(IWin32Window parent, string titre, string message, bool erreur = false)
        {
            using (DialogueFranceGalop dialogue = new DialogueFranceGalop(titre, message, false, erreur))
            {
                dialogue.ShowDialog(parent);
            }
        }
    }
}
