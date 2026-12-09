# Courses hippiques

Projet C# du groupe 4 : Adem Daouadi, Enzo Belo et Axel Rivas.

## Lot Adem du sprint 2

Fonctions disponibles : authentification PBKDF2, session et déconnexion, consultation des chevaux/entraîneurs, chargement des propriétaires, ajout de cheval et suppression d'entraîneur sans cheval. La consultation du menu sert à rendre les opérations de ce lot accessibles ; les autres opérations CRUD restent à intégrer avec les lots Enzo et Axel.

Consultant : lecture seule. Gestionnaire et administrateur : ajout de cheval et suppression d'entraîneur autorisée. Les contrôles sont appliqués dans la BLL, même lors d'un appel sans interface. La désactivation d'un compte ou un changement de rôle invalide sa session lors de la prochaine opération métier.

## Lancement

1. Ouvrir ce dossier dans VS Code, ou `CoursesHippiques.sln` dans Visual Studio.
2. Prérequis : Windows, développement Desktop .NET de Visual Studio, targeting pack .NET Framework 4.8, SQL Server 2019 minimum.
3. La base locale `courses_hippiques` a été créée et chargée le 9 décembre 2026 avec les scripts fournis. Sur un autre poste, suivre `sql/README.md` pour installer une base neuve. Ne pas rejouer le chargement sur une base remplie.
4. Adapter `src/CoursesHippiques.GUI/App.config` à son instance. La configuration fournie utilise `localhost`, l'authentification Windows, le chiffrement et la confiance dans le certificat SQL local de développement. Elle ne contient pas de mot de passe SQL. Sur un serveur de déploiement, utiliser un certificat validé et adapter cette configuration.
5. Compiler avec `Ctrl+Maj+B` dans VS Code, puis exécuter la tâche « Lancer CoursesHippiques ». Dans Visual Studio, choisir GUI comme projet de démarrage et utiliser F5.

Comptes fictifs du jeu : `gestionnaire1`, `admin`, `consultant1`. Mot de passe de démonstration : `PpeDemo2026!`. `ancien_user` est inactif et doit être refusé.

## Maquette

Les écrans reprennent les exports Figma du groupe : barre marine, navigation latérale, vue liste/fiche, carte de connexion et dialogues. Références et adaptations : `design/README.md`. Les fichiers PNG de référence sont versionnés dans `design/reference/`. Utiliser F5 pour actualiser les listes.

## Utilisation

Après connexion, le menu présente les chevaux et les entraîneurs. « Ajouter un cheval » ouvre la saisie complète ; choisir explicitement spécialité, sexe, propriétaire et entraîneur, puis enregistrer. L'identifiant est généré par SQL Server et la grille est relue après succès. « Annuler » ferme la saisie sans écriture.

Dans l'onglet Entraîneurs, sélectionner une ligne puis « Supprimer l'entraîneur ». La confirmation sélectionne Non par défaut. Une fiche liée à un cheval reste protégée, y compris par la contrainte SQL si une relation apparaît entre le contrôle et la suppression. Les entraîneurs initiaux sont tous utilisés : le refus est donc normal sur ce jeu. Les tests utilisent une fiche temporaire libre pour vérifier le succès.

Les listes de personnes affichent nom, prénom et code pour distinguer les homonymes. Une personne supprimée avant la sauvegarde entraîne un refus, et la saisie reste disponible. Les naissances futures et les textes obligatoires vides ou trop longs sont refusés. Les valeurs sont normalisées ainsi : Galop → Plat, Obstacles → Obstacle ; Trot reste Trot. Les valeurs du jeu initial sont conservées.

La déconnexion ferme l'accueil et détruit la session. Le mot de passe n'est pas conservé dans la session. Les erreurs techniques sont traduites en messages adaptés ; les traces ne contiennent ni secrets, ni hachages, ni chaînes de connexion. Journal : `%LOCALAPPDATA%\CoursesHippiques\Logs\application.log`.

## Architecture

- BO : objets métier, dont Cheval, Utilisateur et SessionUtilisateur.
- DAL : connexions courtes et requêtes SQL paramétrées. Les lecteurs, commandes et connexions sont libérés avec `using`.
- BLL : AuthentificationService, GestionFiches et composition ServicesApplication ; validation des données et des droits.
- GUI : formulaires Windows Forms ; aucun accès direct à la DAL. Les formulaires accueil et ajout utilisent une mise en page construite en C#.

Les projets sont au format .NET Framework classique : chaque nouveau fichier doit être déclaré dans son `.csproj` (automatique via l'ajout de fichier dans Visual Studio).

## Vérification

Exécuter `scripts/Test-Adem.ps1` sur une base de développement chargée. Les tests créent leurs propres fiches temporaires et les nettoient, sans réinitialiser ni supprimer les données de référence. Ils vérifient la base, les règles, les droits et capturent les fenêtres dans `work/recette-adem/`.

Pour les six parcours d'interface additionnels, après compilation du projet de recette :

```powershell
& .\tests\CoursesHippiques.Recette\bin\Debug\CoursesHippiques.Recette.exe .\work\recette-adem --interface
```

Le bilan de cette campagne couvre le lot Adem implémenté, pas l'intégralité des 64 cas de recette du sprint. Les éditions de cheval/entraîneur, l'ajout d'entraîneur, la suppression de cheval et la navigation détaillée depuis une fiche entraîneur restent dans les autres lots.

## Git

Branche de travail : `feature/adem-connexion`. Utiliser VS Code pour revoir les changements, les commits et les push. Les fichiers de compilation, captures et résultats locaux sont ignorés. Les réglages personnels de VS Code ne sont pas inclus automatiquement.
