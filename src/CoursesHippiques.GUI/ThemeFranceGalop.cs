using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace CoursesHippiques.GUI
{
    internal static class ThemeFranceGalop
    {
        internal static readonly Color Marine = ColorTranslator.FromHtml("#08264F");
        internal static readonly Color Texte = ColorTranslator.FromHtml("#142441");
        internal static readonly Color Secondaire = ColorTranslator.FromHtml("#61728A");
        internal static readonly Color Panneau = ColorTranslator.FromHtml("#F2F5F8");
        internal static readonly Color Bordure = ColorTranslator.FromHtml("#D4DEEC");
        internal static readonly Color Bleu = ColorTranslator.FromHtml("#005DBB");
        internal static readonly Color Selection = ColorTranslator.FromHtml("#C9E0FF");
        internal static readonly Color Entete = ColorTranslator.FromHtml("#EEF1F5");
        internal static Font Police(float taille = 13, bool gras = false)
        { return new Font("Segoe UI", taille, gras ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Pixel); }
        internal static Label Libelle(string texte, int x, int y, int largeur, int hauteur = 24, float taille = 13, bool gras = false)
        {
            return new LibelleFranceGalop { Text = texte, Location = new Point(x,y), Size = new Size(largeur,hauteur),
                Font = Police(taille,gras), ForeColor = Texte, BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft, AutoEllipsis = true };
        }
        internal static Button Bouton(string texte, bool principal = false)
        { return new BoutonFranceGalop { Text = texte, Principal = principal, Size = new Size(120,32), Font = Police() }; }
        internal static PanneauBordure Encadrer(Control controle, int x, int y, int largeur = 312, int hauteur = 32, bool grise = false)
        {
            var cadre = new PanneauBordure { Location = new Point(x,y), Size = new Size(largeur,hauteur),
                Fond = grise ? Panneau : Color.White, Padding = new Padding(9,5,8,3), BackColor = Color.White };
            controle.Font = Police(); controle.ForeColor = Texte; controle.BackColor = cadre.Fond;
            var texte = controle as TextBox;
            if (texte != null) { texte.BorderStyle = BorderStyle.None; texte.Dock = DockStyle.Fill; }
            var choix = controle as ComboBox;
            if (choix != null) { choix.FlatStyle = FlatStyle.Flat; choix.Dock = DockStyle.Fill; cadre.Padding = new Padding(6,3,3,2); }
            var date = controle as DateTimePicker;
            if (date != null) { date.Dock = DockStyle.Fill; cadre.Padding = new Padding(3); }
            cadre.Controls.Add(controle);
            return cadre;
        }
        internal static DataGridView Grille()
        {
            var grille = new GrilleFranceGalop { ReadOnly = true, AutoGenerateColumns = false,
                AllowUserToAddRows = false, AllowUserToDeleteRows = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None,
                EnableHeadersVisualStyles = false, ColumnHeadersHeight = 30, RowTemplate = { Height = 29 },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                AllowUserToResizeRows = false, GridColor = Bordure, Font = Police() };
            grille.DefaultCellStyle = new DataGridViewCellStyle { BackColor = Color.White, ForeColor = Texte,
                SelectionBackColor = Selection, SelectionForeColor = Texte, Padding = new Padding(8,0,4,0), Font = Police() };
            grille.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle { BackColor = Entete,
                ForeColor = Texte, SelectionBackColor = Entete, Padding = new Padding(8,0,4,0), Font = Police(13,true) };
            return grille;
        }
        internal static void Colonne(DataGridView grille, string propriete, string titre, float poids = 100)
        { grille.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = propriete, HeaderText = titre,
            FillWeight = poids, SortMode = DataGridViewColumnSortMode.NotSortable }); }
        internal static GraphicsPath RectangleArrondi(Rectangle rectangle, int rayon)
        {
            var chemin = new GraphicsPath();
            int d = rayon * 2;
            chemin.AddArc(rectangle.X, rectangle.Y,d,d,180,90);
            chemin.AddArc(rectangle.Right-d,rectangle.Y,d,d,270,90);
            chemin.AddArc(rectangle.Right-d,rectangle.Bottom-d,d,d,0,90);
            chemin.AddArc(rectangle.X,rectangle.Bottom-d,d,d,90,90);
            chemin.CloseFigure(); return chemin;
        }
    }

    internal sealed class LibelleFranceGalop : Label
    {
        internal bool Multiligne { get; set; }
        protected override void OnPaint(PaintEventArgs e)
        {
            var zone = new Rectangle(Padding.Left,Padding.Top,
                Math.Max(0,Width-Padding.Horizontal),Math.Max(0,Height-Padding.Vertical));
            var flags=TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix | (Multiligne ? TextFormatFlags.WordBreak : TextFormatFlags.SingleLine);
            if(AutoEllipsis) flags|=TextFormatFlags.EndEllipsis;
            if(TextAlign==ContentAlignment.MiddleCenter || TextAlign==ContentAlignment.TopCenter || TextAlign==ContentAlignment.BottomCenter)
                flags|=TextFormatFlags.HorizontalCenter;
            else if(TextAlign==ContentAlignment.MiddleRight || TextAlign==ContentAlignment.TopRight || TextAlign==ContentAlignment.BottomRight)
                flags|=TextFormatFlags.Right;
            if(TextAlign==ContentAlignment.MiddleLeft || TextAlign==ContentAlignment.MiddleCenter || TextAlign==ContentAlignment.MiddleRight)
                flags|=TextFormatFlags.VerticalCenter;
            else if(TextAlign==ContentAlignment.BottomLeft || TextAlign==ContentAlignment.BottomCenter || TextAlign==ContentAlignment.BottomRight)
                flags|=TextFormatFlags.Bottom;
            TextRenderer.DrawText(e.Graphics,Text,Font,zone,ForeColor,flags);
        }
    }
    internal sealed class GrilleFranceGalop : DataGridView
    { internal GrilleFranceGalop() { DoubleBuffered = true; } }

    internal sealed class PanneauBordure : Panel
    {
        internal Color Fond { get; set; } = Color.White;
        internal Color Trait { get; set; } = ThemeFranceGalop.Bordure;
        internal PanneauBordure() { DoubleBuffered = true; }
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width < 9 || Height < 9) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var chemin = ThemeFranceGalop.RectangleArrondi(new Rectangle(0,0,Width-1,Height-1),4))
            using (var fond = new SolidBrush(Fond))
            using (var bord = new Pen(Trait))
            { e.Graphics.FillPath(fond,chemin); e.Graphics.DrawPath(bord,chemin); }
        }
    }

    internal sealed class BoutonFranceGalop : Button
    {
        internal bool Principal { get; set; }
        internal bool Navigation { get; set; }
        internal bool Selectionne { get; set; }
        private bool survole;
        internal BoutonFranceGalop() { FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; Cursor = Cursors.Hand; }
        protected override void OnMouseEnter(EventArgs e) { survole = true; Invalidate(); base.OnMouseEnter(e); }
        protected override void OnMouseLeave(EventArgs e) { survole = false; Invalidate(); base.OnMouseLeave(e); }
        protected override void OnPaint(PaintEventArgs e)
        {
            e.Graphics.Clear(Parent == null ? Color.White : Parent.BackColor);
            Color fond = Navigation ? (Selectionne ? ThemeFranceGalop.Selection : ThemeFranceGalop.Panneau)
                : Principal ? ThemeFranceGalop.Bleu : Color.White;
            if (!Enabled && !Navigation) fond = ThemeFranceGalop.Panneau;
            if (survole && Enabled && !Navigation) fond = Principal ? ColorTranslator.FromHtml("#004D9C") : ThemeFranceGalop.Panneau;
            Color texte = !Enabled ? ThemeFranceGalop.Secondaire : Principal && !Navigation ? Color.White : ThemeFranceGalop.Texte;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using (var chemin = ThemeFranceGalop.RectangleArrondi(new Rectangle(0,0,Width-1,Height-1),4))
            using (var remplissage = new SolidBrush(fond))
            using (var trait = new Pen(Navigation || Principal ? fond : ThemeFranceGalop.Bordure))
            { e.Graphics.FillPath(remplissage,chemin); e.Graphics.DrawPath(trait,chemin); }
            var zone = Navigation ? new Rectangle(12,0,Width-16,Height) : ClientRectangle;
            TextRenderer.DrawText(e.Graphics,Text,Font,zone,texte,
                TextFormatFlags.VerticalCenter | (Navigation ? TextFormatFlags.Left : TextFormatFlags.HorizontalCenter));
            if (Focused && ShowFocusCues) ControlPaint.DrawFocusRectangle(e.Graphics,new Rectangle(4,4,Width-8,Height-8),texte,fond);
        }
    }

    public class FrmFranceGalop : Form
    {
        protected Panel Surface { get; private set; }
        private readonly Label titre;
        private readonly Label embleme;
        protected Button Agrandir { get; private set; }
        [DllImport("user32.dll")] private static extern bool ReleaseCapture();
        [DllImport("user32.dll")] private static extern IntPtr SendMessage(IntPtr hWnd, int message, IntPtr wParam, IntPtr lParam);

        public FrmFranceGalop()
        {
            DoubleBuffered = true; AutoScaleMode = AutoScaleMode.None;
            BackColor = Color.White; ForeColor = ThemeFranceGalop.Texte; Font = ThemeFranceGalop.Police();
            FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.CenterScreen;
            Surface = new Panel { Dock = DockStyle.Fill, BackColor = Color.White };
            var barre = new Panel { Dock = DockStyle.Top, Height = 34, BackColor = ThemeFranceGalop.Marine };
            embleme = ThemeFranceGalop.Libelle("♞",12,0,25,34,19);
            embleme.ForeColor = Color.White; embleme.Font = new Font("Segoe UI Symbol",19,GraphicsUnit.Pixel);
            titre = ThemeFranceGalop.Libelle("France Galop",40,0,650,34,14); titre.ForeColor = Color.White;
            barre.Controls.Add(embleme); barre.Controls.Add(titre);
            var fermer = ControleFenetre("×", () => Close());
            Agrandir = ControleFenetre("□", () => WindowState = WindowState == FormWindowState.Maximized ? FormWindowState.Normal : FormWindowState.Maximized);
            var reduire = ControleFenetre("—", () => WindowState = FormWindowState.Minimized);
            barre.Controls.Add(fermer); barre.Controls.Add(Agrandir); barre.Controls.Add(reduire);
            barre.Resize += (s,e) => { fermer.Left=barre.Width-46; Agrandir.Left=barre.Width-92; reduire.Left=barre.Width-138; titre.Width=Math.Max(120,barre.Width-titre.Left-146); };
            MouseEventHandler deplacer = (s,e) => { if (e.Button == MouseButtons.Left) { ReleaseCapture(); SendMessage(Handle,0xA1,new IntPtr(2),IntPtr.Zero); } };
            barre.MouseDown += deplacer; titre.MouseDown += deplacer; embleme.MouseDown += deplacer;
            Controls.Add(Surface); Controls.Add(barre);
        }
        private static Button ControleFenetre(string texte, Action action)
        {
            var bouton = new Button { Text = texte, FlatStyle = FlatStyle.Flat, BackColor = ThemeFranceGalop.Marine,
                ForeColor = Color.White, Size = new Size(46,34), Top = 0, Font = ThemeFranceGalop.Police(17), TabStop = false };
            bouton.FlatAppearance.BorderSize = 0; bouton.FlatAppearance.MouseOverBackColor = ColorTranslator.FromHtml("#264365");
            bouton.Click += (s,e) => action(); return bouton;
        }
        protected void Titrer(string ecran,bool marque=true) { Text = marque ? "France Galop — " + ecran : ecran; titre.Text = Text; embleme.Visible=marque; titre.Left=marque ? 40 : 14; titre.Width=Math.Max(120,Width-titre.Left-146); }
    }

    internal sealed class DialogueFranceGalop : FrmFranceGalop
    {
        internal DialogueFranceGalop(string titre, string message, bool confirmation, bool erreur = false)
        {
            Titrer(titre,false); ClientSize = new Size(520,228); Agrandir.Visible = false;
            var texte = ThemeFranceGalop.Libelle(message,24,28,472,85);
            ((LibelleFranceGalop)texte).Multiligne = true; texte.TextAlign = ContentAlignment.TopLeft;
            if (erreur) texte.ForeColor = ColorTranslator.FromHtml("#C5364D");
            Surface.Controls.Add(texte);
            var confirmer = ThemeFranceGalop.Bouton(confirmation ? "Confirmer" : "Fermer",true);
            confirmer.Location = new Point(376,142); confirmer.DialogResult = DialogResult.OK;
            Surface.Controls.Add(confirmer);
            if (confirmation)
            {
                var annuler = ThemeFranceGalop.Bouton("Annuler"); annuler.Location = new Point(240,142);
                annuler.DialogResult = DialogResult.Cancel; Surface.Controls.Add(annuler);
                AcceptButton = annuler; CancelButton = annuler; ActiveControl = annuler;
            }
            else { AcceptButton = confirmer; CancelButton = confirmer; }
        }
        internal static bool Confirmer(IWin32Window parent,string titre,string message)
        { using(var fenetre = new DialogueFranceGalop(titre,message,true)) return fenetre.ShowDialog(parent)==DialogResult.OK; }
        internal static void Informer(IWin32Window parent,string titre,string message,bool erreur=false)
        { using(var fenetre = new DialogueFranceGalop(titre,message,false,erreur)) fenetre.ShowDialog(parent); }
    }
}
