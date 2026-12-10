using System;
using System.Security.Cryptography;

namespace CoursesHippiques.BLL
{
    public static class VerificateurMotDePasse
    {
        // REPERE A40 - ADEM - Vérifie un mot de passe contre le hachage déjà enregistré.
        // Ce calcul est isolé car les cours ADO.NET n'expliquent pas la cryptographie.
        // Retourne true si le résultat correspond ; aucun mot de passe n'est déchiffré.
        public static bool Verifier(string motDePasse, string hachageStocke)
        {
            if (string.IsNullOrEmpty(motDePasse)
                || string.IsNullOrWhiteSpace(hachageStocke))
                return false;

            // REPERE A41 - Le format stocké contient quatre parties séparées par $.
            // On vérifie le nom de l'algorithme et le nombre d'itérations du jeu existant.
            string[] elements = hachageStocke.Split('$');

            if (elements.Length != 4
                || elements[0] != "pbkdf2-sha256"
                || elements[1] != "600000")
                return false;


            byte[] sel;
            byte[] hachageAttendu;

            try
            {
                // REPERE A42 - Base64 encode des octets sous forme de texte ; ce n'est pas un chiffrement.
                // On reconstruit le sel et le résultat attendus pour pouvoir les comparer.
                sel = Convert.FromBase64String(elements[2]);
                hachageAttendu = Convert.FromBase64String(elements[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (sel.Length != 16 || hachageAttendu.Length != 32)
                return false;

            byte[] hachageCalcule;

            // REPERE A43 - .NET calcule PBKDF2 avec le mot de passe saisi, le sel, 600000 itérations et SHA-256.
            // GetBytes(32) demande un résultat de 32 octets compatible avec les comptes SQL.
            using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(
                motDePasse, sel, 600000, HashAlgorithmName.SHA256))
            {
                hachageCalcule = deriveBytes.GetBytes(32);

            }

            // REPERE A44 - Compare tous les octets. ^ détecte les bits différents ; |= les accumule.
            // Le résultat reste 0 uniquement si les deux tableaux sont identiques.
            // La boucle ne s'arrête pas au premier octet différent.
            int difference = 0;

            for (int i = 0; i < hachageAttendu.Length; i++)
            {
                difference |= hachageAttendu[i] ^ hachageCalcule[i];
            }
            return difference == 0;
        }
    }
}
