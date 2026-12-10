using System;
using System.Configuration;
using System.Windows.Forms;
using CoursesHippiques.BLL;

namespace CoursesHippiques.GUI
{
    internal static class Program
    {
        [STAThread]
        // REPERE A01 - Démarrage de l'application. Lit App.config et transmet sa chaîne à la BLL.
        // La GUI ne crée pas de SqlConnection : elle passe par GestionUtilisateurs.
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                GestionUtilisateurs.SetchaineConnexion(ConfigurationManager.ConnectionStrings["CoursesHippiques"]);
                Application.Run(new FrmConnexion());
            }
            catch (Exception erreur)
            {
                MessageBox.Show("Impossible de démarrer l'application. " + erreur.Message,
                    "Démarrage", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
