using System;
using System.Diagnostics;
using System.Windows.Forms;
using CoursesHippiques.BLL;

namespace CoursesHippiques.GUI
{
    internal static class ErreursInterface
    {
        internal static void Afficher(IWin32Window parent, Exception erreur)
        {
            bool attendue = erreur is RegleMetierException || erreur is AccesRefuseException
                || erreur is DonneesIndisponiblesException;
            if (!attendue) Trace.TraceError("Interface : {0}", erreur.GetType().FullName);
            MessageBox.Show(parent, attendue ? erreur.Message :
                "L'opération n'a pas pu être terminée. Réessaie ou contacte le responsable du projet.",
                "Courses hippiques", MessageBoxButtons.OK, attendue ? MessageBoxIcon.Warning : MessageBoxIcon.Error);
        }
    }
}
