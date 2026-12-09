using System;
using System.Data.SqlClient;
using System.Diagnostics;

namespace CoursesHippiques.BLL
{
    public class RegleMetierException : Exception
    { public RegleMetierException(string message) : base(message) { } }
    public class AccesRefuseException : Exception
    { public AccesRefuseException(string message) : base(message) { } }
    public class DonneesIndisponiblesException : Exception
    { public DonneesIndisponiblesException(string message, Exception cause) : base(message, cause) { } }

    internal static class AccesDonnees
    {
        internal static T Executer<T>(Func<T> action)
        {
            try { return action(); }
            catch (SqlException erreur)
            {
                // Ne jamais journaliser les identifiants, secrets ou chaînes de connexion.
                Trace.TraceError("SQL : erreur numéro {0}", erreur.Number);
                throw new DonneesIndisponiblesException(
                    "La base de données est indisponible. Vérifie le serveur SQL puis réessaie.", erreur);
            }
        }
    }
}
