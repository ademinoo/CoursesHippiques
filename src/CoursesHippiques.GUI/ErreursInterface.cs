using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace CoursesHippiques.GUI
{
    internal static class ErreursInterface
    {
        // REPERE A86 - COMMUN - Affiche une erreur par MessageBox.
        // Les détails SQL ne sont pas montrés ; les refus de saisie/droits gardent un message utile.
        internal static void Afficher(IWin32Window parent, Exception erreur)
        {
            string message;
            if (erreur is SqlException)
            {
                message = "La base de données est inaccessible ou l'opération SQL a échoué. Vérifie le serveur et la configuration.";
            }
            else if (erreur is ArgumentException || erreur is UnauthorizedAccessException)
            {
                message = erreur.Message;
            }
            else
            {
                message = "L'opération n'a pas pu être terminée.";
            }
            MessageBox.Show(parent, message, "Opération refusée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
