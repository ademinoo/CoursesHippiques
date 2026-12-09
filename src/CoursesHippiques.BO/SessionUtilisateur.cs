namespace CoursesHippiques.BO
{
    public class SessionUtilisateur
    {
        public int IdUtilisateur {get ; private set;}
        public string Identifiant {get ; private set;}
        public string Role {get ; private set;}

        public SessionUtilisateur(
            int idUtilisateur,
            string identifiant,
            string role)
        {
            IdUtilisateur = idUtilisateur;
            Identifiant = identifiant;
            Role = role;
        }


    }
}