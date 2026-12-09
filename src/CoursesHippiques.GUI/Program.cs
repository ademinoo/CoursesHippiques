using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using CoursesHippiques.BLL;

namespace CoursesHippiques.GUI
{
    // Point de depart de l application Windows Forms. Les tests sont dans ProgramTests.cs.
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Prepare l affichage des fenetres.
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                // Enregistre les erreurs techniques dans un fichier local.
                string journal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CoursesHippiques", "Logs");
                Directory.CreateDirectory(journal);
                Trace.Listeners.Add(new TextWriterTraceListener(Path.Combine(journal, "application.log")));
                Trace.AutoFlush = true;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            // Affiche un message si une erreur non prevue arrive dans une fenetre.
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ErreursInterface.Afficher(null, e.Exception);
            try
            {
                // Lit la connexion SQL depuis App.config.
                var configuration = ConfigurationManager.ConnectionStrings["CoursesHippiques"];
                if (configuration == null || string.IsNullOrWhiteSpace(configuration.ConnectionString))
                {
                    MessageBox.Show("Renseigne la connexion CoursesHippiques dans le fichier de configuration.", "Configuration manquante");
                    return;
                }
                // Prepare les services puis ouvre la fenetre de connexion.
                var services = new ServicesApplication(configuration.ConnectionString);
                Application.Run(new FrmConnexion(services));
            }
            catch (ConfigurationErrorsException)
            { MessageBox.Show("Le fichier de configuration est invalide.", "Configuration"); }
            catch (Exception erreur) { ErreursInterface.Afficher(null, erreur); }
            finally { Trace.Flush(); }
        }
    }
}
