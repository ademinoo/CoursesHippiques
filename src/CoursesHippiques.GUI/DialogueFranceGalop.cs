using System.Windows.Forms;

namespace CoursesHippiques.GUI
{
    internal partial class DialogueFranceGalop : Form
    {
        public DialogueFranceGalop()
        {
            InitializeComponent();
        }

        internal DialogueFranceGalop(string titre, string message, bool confirmation, bool erreur = false) : this()
        {
            Text = bandeau.Text = titre;
            texte.Text = message;
            if (!confirmation)
            {
                annuler.Visible = false;
                confirmer.Text = "Fermer";
                AcceptButton = CancelButton = confirmer;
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
