namespace CoursesHippiques.BO
{
    // REPERE A03 - Identité de la personne connectée : code, identifiant et rôle.
    // La session reste en mémoire ; elle ne contient ni mot de passe ni hachage.
    public class SessionUtilisateur
    {
        public int IdUtilisateur
        {
            get; private set;
        }
        public string Identifiant
        {
            get; private set;
        }
        public string Role
        {
            get; private set;
        }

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
