using CoursesHippiques.DAL;

namespace CoursesHippiques.BLL
{
    public sealed class ServicesApplication
    {
        public AuthentificationService Authentification { get; private set; }
        public GestionFiches Fiches { get; private set; }

        public ServicesApplication(string chaineConnexion)
        {
            var fabrique = new FabriqueConnexion(chaineConnexion);
            Authentification = new AuthentificationService(new UtilisateurDAO(fabrique));
            Fiches = new GestionFiches(Authentification, new ProprietaireDAO(fabrique),
                new EntraineurDAO(fabrique), new ChevalDAO(fabrique));
        }
    }
}
