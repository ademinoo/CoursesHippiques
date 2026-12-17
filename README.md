# Courses hippiques — groupe 4

Projet C# Windows Forms de BTS SIO SLAM : Adem Daouadi, Enzo Belo et Axel Rivas.

[Guide de l’équipe pour les sprints 2 et 3 (PDF)](docs/Guide-equipe-Sprints-2-3.pdf) · Fiches individuelles, repères cliquables, démonstrations et tests.

## Organisation conforme au TP en couches

| Projet | Role |
| --- | --- |
| BO | Classes du domaine : Personne, Utilisateur, SessionUtilisateur, Cheval... |
| DAL | ConnexionBD et les DAO contenant les requetes SQL parametrees |
| BLL | GestionUtilisateurs, GestionFicheCheval, GestionFicheEntraineur et GestionFicheCourse : actions et controles metier |
| GUI | Formulaires et controles Windows Forms standards |

La GUI reference BO et BLL ; BLL reference BO et DAL ; DAL reference BO. La GUI ne fait aucune requete SQL. La configuration suit le TP : GUI → GestionUtilisateurs.SetchaineConnexion → ConnexionBD.

Les DAO utilisent ConnexionBD.GetConnexionBD().GetSqlConnexion(), SqlCommand et SqlDataReader. La connexion est fermee dans finally. Les ecritures utilisent des parametres SQL et ExecuteNonQuery pour les modifications/suppressions et ExecuteReader avec Read pour les resultats des SELECT ou des INSERT avec OUTPUT.

## Fonctions disponibles

- Adem : connexion, session, droits, consultation chevaux/entraineurs, chargement des proprietaires, ajout de cheval et suppression d'entraineur sans cheval.
- Axel : modification d'entraineur et suppression de cheval sans engagement.
- Enzo : ajout d'entraineur et modification de cheval, recuperes depuis GitHub et raccordes a la BLL locale.

### Sprint 3 - Fiche course

La répartition prévue attribue l’ajout à Axel, la modification à Adem et la liste à Enzo. Les deux modes de saisie partagent le formulaire `FrmCourse`. Clique sur **Courses** dans la barre latérale pour afficher la liste à gauche et le détail à droite, comme pour les chevaux et les entraîneurs. La liste est triée par date puis par code. **F5** actualise les données et conserve la sélection si la course existe toujours.

- Le consultant peut sélectionner chaque ligne et consulter les conditions et les cinq allocations.
- **Ajouter** ouvre une fiche vierge. SQL Server génère le code de la nouvelle course.
- **Modifier** ouvre la fiche de la ligne sélectionnée, déjà remplie. Le code est en lecture seule. **Annuler** ferme sans écrire.
- Après enregistrement, la liste est rechargée et la course enregistrée est sélectionnée, même si sa date a changé.
- Laisse les limites d’effectif et d’âge vides pour les retirer. Zéro est une limite explicite. Les cinq allocations acceptent la virgule ou le point, sans séparateur de milliers.
- La fiche verrouille les arrivées définitives. Une modification doit rester compatible avec les chevaux engagés, en tenant compte de leur âge à la date de la course.

La gestion des courses ne prévoit pas de suppression. Les boutons d’écriture sont réservés au gestionnaire et à l’administrateur. La table existante suffit, sans réinitialisation de la base.

Les entrées Engagements et Résultats restent désactivées. Aucun ecran de gestion des proprietaires ou jockeys n'est demande ; leurs donnees sont dans le jeu d'essai.

## Installation et lancement

1. Utiliser Windows, Visual Studio avec Developpement Desktop .NET et le pack de ciblage .NET Framework 4.8. SQL Server 2019 minimum est requis par le sujet.
2. Sur un poste neuf, suivre sql/README.md pour creer une base vide et charger le jeu. Ne pas rejouer le chargement sur une base remplie.
3. Adapter src/CoursesHippiques.GUI/App.config. localhost designe le poste qui lance le programme ; l'authentification SQL utilise ici le compte Windows.
4. Visual Studio 2026 : ouvrir CoursesHippiques.sln, laisser charger les quatre projets et lancer CoursesHippiques.GUI avec F5. Le fichier .vsconfig declare les composants requis. Ne pas ouvrir seulement un fichier .cs ou une bibliotheque BO/BLL/DAL pour lancer l'application.
5. VS Code : installer l'extension Microsoft C# recommandee ; Ctrl+Maj+B compile et F5 utilise le debogueur clr. Les outils de compilation Visual Studio restent necessaires pour .NET Framework.

Le lancement peut aussi se faire avec scripts/Build.ps1 puis src/CoursesHippiques.GUI/bin/Debug/CoursesHippiques.GUI.exe.

Comptes fictifs : admin, gestionnaire1 et consultant1. Mot de passe de demonstration : PpeDemo2026! Le compte ancien_user est inactif. Le consultant peut lire, mais pas modifier les donnees.

Les mots de passe SQL restent haches au format PBKDF2 du jeu existant. Ce calcul, isole dans VerificateurMotDePasse, est une adaptation aux specifications du projet et non un exemple fourni dans les TP ADO.NET.

## Modifier les écrans dans Visual Studio

Dans `CoursesHippiques.GUI`, sélectionne `FrmConnexion.cs`, `FrmAccueil.cs`, `FrmCheval.cs`, `FrmEntraineur.cs`, `FrmCourse.cs` ou `DialogueFranceGalop.cs`. Appuie sur **Maj+F7** pour ouvrir le concepteur, puis sur **F4** pour modifier les propriétés du contrôle sélectionné. **F7** revient au code des événements.

Sur l’accueil, les trois fiches et les trois grilles occupent les mêmes emplacements. Dans **Affichage → Autres fenêtres → Plan du document**, sélectionne `ficheCheval`, `ficheEntraineur` ou `ficheCourse`, puis utilise **Mettre au premier plan**. Fais de même avec `grilleChevaux`, `grilleEntraineurs` ou `grilleCourses` sous `cadreListe`. La navigation choisit les contrôles visibles à l’exécution.

Pour déplacer un champ qui remplit son cadre, déplace le panneau qui le contient. Les propriétés `Anchor` et `Dock` règlent le redimensionnement. Les données, les droits et les titres qui changent selon le mode restent gérés en C#. Enregistre et versionne ensemble le formulaire, son `.Designer.cs`, son éventuel `.resx` et les changements du projet.

## Utilisation

Apres connexion, selectionner Chevaux, Entraineurs ou Courses dans le menu. F5 actualise les listes.

Chevaux : Ajouter ouvre la saisie ; choisir sexe, specialite, proprietaire et entraineur. SQL genere le code. Annuler ne cree aucune ligne. Supprimer demande confirmation et refuse un cheval engage.

Entraineurs : Ajouter ouvre une nouvelle fiche ; Modifier ouvre une fiche preremplie. Le code est genere lors de l'ajout et reste en lecture seule en modification. Supprimer refuse une fiche associee a un cheval. Les entraineurs du jeu initial sont utilises : le refus est normal. Un double clic sur un cheval de la fiche entraineur selectionne sa fiche dans la vue Chevaux.

Chevaux : Modifier reutilise le formulaire avec les valeurs actuelles, y compris les references proprietaire/entraineur. L'identifiant est conserve. Annuler ne modifie pas la base.

Les listes sont relues apres une ecriture. La fermeture de l'accueil detruit la session. Les dates s'affichent en JJ/MM/AAAA ; l'age est calcule a partir de la naissance. Les libelles Galop/Obstacles correspondent aux valeurs SQL Plat/Obstacle.

## Verification

```powershell
.\scripts\Build.ps1
.\scripts\Build.ps1 -Configuration Release
.\scripts\Test-Adem.ps1
& .\tests\CoursesHippiques.Recette\bin\Debug\CoursesHippiques.Recette.exe .\work\recette-adem --interface
```

La recette utilise une base locale de developpement chargee, cree des fiches temporaires et les nettoie sans reinitialiser les tables. Les outils de recette sont distincts du code de l'application. La recette inclut la fiche course et couvre 70 contrôles métier/SQL et 12 parcours d’interface. Le fichier de recette s'appelle ProgramTests.cs, comme dans la version d'Enzo.

## References et explications

- docs/Alignement_cours.md : correspondance avec les cours et changements de cette reprise.
- design/reference et design/README.md : exports de maquette et adaptations.
- Les validations anterieures sont historiques : les anciens noms ServicesApplication, FabriqueConnexion et AuthentificationService ont ete remplaces dans la reprise du code.

Les projets sont au format classique .NET Framework : chaque nouveau fichier doit etre inclus dans son .csproj. Les caches, compilations et resultats locaux sont ignores par Git. Les fonctions Enzo proviennent du commit 9b3149d, fusionne sur main dans 06660f5 ; leurs appels ont ete adaptes pour conserver l'organisation locale ConnexionBD/GestionUtilisateurs.

## Sprint 3 - Liste des courses (Enzo)

`FrmAccueil.Actualiser` appelle `GestionFicheCourse.ListerCourses`, qui vérifie la session puis appelle `CourseDAO.Lister`. La grille utilise la liste des objets `Course` comme source de données. Le changement de ligne déclenche la mise à jour de la fiche en lecture seule. Le placement des contrôles est défini dans `FrmAccueil.Designer.cs`.
