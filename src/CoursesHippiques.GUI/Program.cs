using System;
using System.Configuration;
using System.Diagnostics;
using System.IO;
using System.Windows.Forms;
using CoursesHippiques.BLL;

namespace CoursesHippiques.GUI
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            try
            {
                string journal = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "CoursesHippiques", "Logs");
                Directory.CreateDirectory(journal);
                Trace.Listeners.Add(new TextWriterTraceListener(Path.Combine(journal, "application.log")));
                Trace.AutoFlush = true;
            }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) => ErreursInterface.Afficher(null, e.Exception);
            try
            {
                var configuration = ConfigurationManager.ConnectionStrings["CoursesHippiques"];
                if (configuration == null || string.IsNullOrWhiteSpace(configuration.ConnectionString))
                {
                    MessageBox.Show("Renseigne la connexion CoursesHippiques dans le fichier de configuration.", "Configuration manquante");
                    return;
                }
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
