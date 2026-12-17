# Vérifications du lot Adem

Après la reprise pédagogique, les scénarios appellent directement GestionUtilisateurs, GestionFicheCheval, GestionFicheEntraineur et GestionFicheCourse. La panne SQL est vérifiée par SqlException ; sa présentation relève de ErreursInterface. La recette reste un outil de développement séparé du code applicatif simplifié de src.

La campagne principale est un programme de recette C# ciblant .NET Framework 4.8, sans paquet de test à télécharger. Elle appelle les véritables services BLL et DAO sur SQL Server local. Elle exige le jeu fourni ; elle ne crée pas ni ne réinitialise la base.

Lancer `scripts/Test-Adem.ps1` à la racine. Puis lancer le même exécutable avec le deuxième argument `--interface` pour tester les boutons de connexion et le chargement des sélections. Ces douze parcours peuvent brièvement afficher les fenêtres. Le résultat est non nul en cas d'échec.

Les fiches temporaires portent un préfixe aléatoire `RECETTE_ADEM_`. Le nettoyage en `finally` vise uniquement ce préfixe. Si le processus est interrompu brutalement, des fiches temporaires peuvent subsister ; les examiner avant toute suppression manuelle. Aucune table n'est vidée et les identifiants générés ne sont pas remis à zéro.

Couverture principale : authentification et refus, compte inactif, injection SQL, lecture DAO, persistance de tous les champs d'un cheval, apostrophes/accents, limites, références, suppression autorisée/refusée, contrainte FK, droits du consultant, déconnexion, invalidation de session, erreur SQL et captures des écrans.

Résultats et images : `work/recette-adem/`. Cette campagne technique ne remplace pas la recette croisée des fonctions d'Enzo et Axel ni la validation finale par l'équipe.

## Extension lot Axel - 10 decembre 2026

La recette inclut la modification d'entraineur, les validations et droits, la suppression d'un cheval libre et le refus pour un cheval engage. Total : 55 controles metier et 8 parcours avec --interface. Les donnees temporaires sont nettoyees.

## Sprint 3 - Liste des courses (Enzo)

Les tests vérifient les droits de lecture, le nombre de courses et le tri par date puis par code. Dans la vue Courses, vérifier la grille et la fiche de droite, les cinq allocations et les conditions facultatives. La touche F5 recharge les données. Une erreur de lecture vide les anciennes lignes. La capture est enregistrée dans `work/recette-adem/accueil-courses.png`.

## Sprint 3 - Ajout et modification d’une course

La campagne métier vérifie la création sans condition, la relecture, les cinq allocations, la modification à code constant, les valeurs invalides, les engagements, l’arrivée définitive et les droits du consultant. Les tests travaillent sur des courses temporaires dans la base de développement.

La campagne interface ouvre la vue Courses, teste les boutons Ajouter et Modifier, vérifie le préremplissage, l’annulation et la sélection après changement de date. Le consultant peut lire sans modifier. La capture est enregistrée dans `work/recette-adem/modification-course.png`.
