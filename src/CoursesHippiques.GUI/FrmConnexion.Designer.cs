using System;
using System.Drawing;
using System.Windows.Forms;

namespace CoursesHippiques.GUI
{
    partial class FrmConnexion
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtIdentifiant;
        private TextBox txtMotDePasse;
        private Button btnConnexion;
        private Label lblMessage;
        private Label logoFranceGalop, titreFranceGalop, sousTitre, piedConnexion;
        private Panel carteConnexion;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        // REPERE A57 - Crée les contrôles, règle leur présentation et relie les événements aux méthodes.
        // Ce fichier concerne l’interface ; il ne doit contenir aucune requête SQL.
        private void InitializeComponent()
        {
            SuspendLayout();
            Titrer("Connexion"); ClientSize = new Size(1280,640); MinimumSize = new Size(900,600);
            logoFranceGalop = ThemeFranceGalop.Libelle("♞",0,35,60,55,48);
            logoFranceGalop.Font = new Font("Segoe UI Symbol",48,GraphicsUnit.Pixel);
            logoFranceGalop.AutoEllipsis = false; logoFranceGalop.Size = new Size(100,70); logoFranceGalop.TextAlign = ContentAlignment.MiddleCenter; logoFranceGalop.ForeColor = ThemeFranceGalop.Marine;
            titreFranceGalop = ThemeFranceGalop.Libelle("FRANCE GALOP",0,94,500,40,30,true);
            titreFranceGalop.TextAlign = ContentAlignment.MiddleCenter; titreFranceGalop.ForeColor = ThemeFranceGalop.Marine;
            sousTitre = ThemeFranceGalop.Libelle("Application de gestion des courses hippiques",0,138,600,26,14);
            sousTitre.TextAlign = ContentAlignment.MiddleCenter; sousTitre.ForeColor = ThemeFranceGalop.Secondaire;
            carteConnexion = new Panel { Size = new Size(504,274), BorderStyle = BorderStyle.FixedSingle,
                BackColor = ThemeFranceGalop.Panneau };
            carteConnexion.Controls.Add(ThemeFranceGalop.Libelle("Connexion",28,20,400,32,20,true));
            carteConnexion.Controls.Add(ThemeFranceGalop.Libelle("Identifiant",28,72,125,32));
            carteConnexion.Controls.Add(ThemeFranceGalop.Libelle("Mot de passe",28,116,125,32));
            txtIdentifiant = new TextBox { Name = "txtIdentifiant", MaxLength = 80, TabIndex = 0 };
            txtMotDePasse = new TextBox { Name = "txtMotDePasse", UseSystemPasswordChar = true, TabIndex = 1 };
            carteConnexion.Controls.Add(ThemeFranceGalop.Encadrer(txtIdentifiant,164,72));
            carteConnexion.Controls.Add(ThemeFranceGalop.Encadrer(txtMotDePasse,164,116));
            btnConnexion = ThemeFranceGalop.Bouton("Se connecter",true);
            btnConnexion.Name = "btnConnexion"; btnConnexion.Location = new Point(164,174); btnConnexion.TabIndex = 2;
            // REPERE A58 - += relie le clic à SeConnecter, située dans FrmConnexion.cs.
            btnConnexion.Click += SeConnecter; carteConnexion.Controls.Add(btnConnexion);
            lblMessage = ThemeFranceGalop.Libelle("",28,162,448,32,12);
            lblMessage.Name = "lblMessage"; lblMessage.Visible = false; lblMessage.Padding = new Padding(8,0,0,0);
            lblMessage.TextChanged += MessageConnexion_Modifie;
            carteConnexion.Controls.Add(lblMessage);
            piedConnexion = ThemeFranceGalop.Libelle("Gestion des chevaux, des courses et des engagements",0,490,700,28,12);
            piedConnexion.TextAlign = ContentAlignment.MiddleCenter; piedConnexion.ForeColor = ThemeFranceGalop.Secondaire;
            Surface.Controls.AddRange(new Control[] { logoFranceGalop,titreFranceGalop,sousTitre,carteConnexion,piedConnexion });
            Surface.Resize += Surface_Redimensionnee;
            AcceptButton = btnConnexion; ResumeLayout(false); PositionnerConnexion();
        }

        private void Surface_Redimensionnee(object sender, EventArgs e)
        {
            PositionnerConnexion();
        }

        // REPERE A60 - Affiche ou masque le message et décale le bouton pour éviter un chevauchement.
        private void MessageConnexion_Modifie(object sender, EventArgs e)
        {
            lblMessage.Visible = !string.IsNullOrEmpty(lblMessage.Text);
            lblMessage.ForeColor = Color.DarkRed;
            btnConnexion.Top = 174;
            if (lblMessage.Visible) btnConnexion.Top = 210;
        }

        // REPERE A59 - Recalcule les positions des éléments quand la fenêtre change de taille.
        private void PositionnerConnexion()
        {
            int centre = Surface.ClientSize.Width / 2;
            int decalage = Math.Max(0,(Surface.ClientSize.Height-606)/2);
            logoFranceGalop.Location = new Point(centre-50,25+decalage);
            titreFranceGalop.Location = new Point(centre-250,88+decalage);
            sousTitre.Location = new Point(centre-300,135+decalage);
            carteConnexion.Location = new Point(centre-252,196+decalage);
            piedConnexion.Location = new Point(centre-350,490+decalage);
        }
    }
}
