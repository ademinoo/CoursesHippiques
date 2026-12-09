using System;
using System.Security.Cryptography;

namespace CoursesHippiques.BLL
{
    public static class VerificateurMotDePasse
    {
        public static bool Verifier(string motDePasse, string hachageStocke)
        {
            if (string.IsNullOrEmpty(motDePasse)
                || string.IsNullOrWhiteSpace(hachageStocke))
                return false;

            string[] elements = hachageStocke.Split('$');

            if (elements.Length !=4
                || elements[0] != "pbkdf2-sha256"
                || elements[1] != "600000")
               return false;


            byte[] sel;
            byte[] hachageAttendu;

            try
            {
                sel = Convert.FromBase64String(elements[2]);
                hachageAttendu = Convert.FromBase64String(elements[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            if (sel.Length != 16 || hachageAttendu.Length !=32)
                return false;

            byte[] hachageCalcule;

            using (Rfc2898DeriveBytes deriveBytes = new Rfc2898DeriveBytes(
                motDePasse, sel, 600000, HashAlgorithmName.SHA256))
            {
                hachageCalcule = deriveBytes.GetBytes(32);

            }

            int difference = 0;

            for (int i = 0; i < hachageAttendu.Length; i++)
            {
                difference |= hachageAttendu[i] ^ hachageCalcule[i];
            }
            return difference == 0;
        }
    }
}
