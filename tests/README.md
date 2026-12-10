# Vérifications du lot Adem

La campagne principale est un programme de recette C# ciblant .NET Framework 4.8, sans paquet de test à télécharger. Elle appelle les véritables services BLL et DAO sur SQL Server local. Elle exige le jeu fourni ; elle ne crée pas ni ne réinitialise la base.

Lancer `scripts/Test-Adem.ps1` à la racine. Puis lancer le même exécutable avec le deuxième argument `--interface` pour tester les boutons de connexion et le chargement des sélections. Ces quatre tests peuvent brièvement afficher les fenêtres. Le résultat est non nul en cas d'échec.

Les fiches temporaires portent un préfixe aléatoire `RECETTE_ADEM_`. Le nettoyage en `finally` vise uniquement ce préfixe. Si le processus est interrompu brutalement, des fiches temporaires peuvent subsister ; les examiner avant toute suppression manuelle. Aucune table n'est vidée et les identifiants générés ne sont pas remis à zéro.

Couverture principale : authentification et refus, compte inactif, injection SQL, lecture DAO, persistance de tous les champs d'un cheval, apostrophes/accents, limites, références, suppression autorisée/refusée, contrainte FK, droits du consultant, déconnexion, invalidation de session, erreur SQL et captures des écrans.

Résultats et images : `work/recette-adem/`. Cette campagne technique ne remplace pas la recette croisée des fonctions d'Enzo et Axel ni la validation finale par l'équipe.

## Extension lot Axel - 10 decembre 2026

La recette inclut la modification d'entraineur, les validations et droits, la suppression d'un cheval libre et le refus pour un cheval engage. Total : 55 controles metier et 8 parcours avec --interface. Les donnees temporaires sont nettoyees.

## Vérifications du lot Enzo

La campagne principale inclut l'ajout d'entraîneur (persistance, accents, apostrophes, validations sans insertion), la modification de cheval (identifiant conservé, tous les champs et références, refus sans modification) et le refus des écritures pour le consultant. Elle utilise les mêmes fiches temporaires et le même nettoyage que la campagne Adem. Les tests SQL doivent être exécutés sur Windows avec une base de développement chargée.

Contrôle sans SQL ni interface, également exécutable sur Mac avec Mono :

```sh
msbuild tests/CoursesHippiques.Recette/CoursesHippiques.Recette.csproj /p:Configuration=Debug /p:UseSharedCompilation=false /nologo /verbosity:minimal
mono tests/CoursesHippiques.Recette/bin/Debug/CoursesHippiques.Recette.exe --sans-base
```

Ce contrôle vérifie que les deux nouvelles méthodes BLL refusent les écritures sans session avant tout accès SQL.

Recette manuelle sous Windows : se connecter comme gestionnaire, ajouter un entraîneur, vérifier les champs dans la liste, puis annuler un second ajout et vérifier l'absence de nouvelle ligne. Modifier tous les champs d'un cheval, notamment ses références, vérifier la fiche après relecture puis après reconnexion. Annuler une modification et vérifier que les anciennes valeurs restent présentes. Essayer des champs vides, trop longs, une naissance future et des références supprimées pendant la saisie. Répéter avec le compte administrateur. Comme consultant, vérifier que les boutons Ajouter et Modifier sont désactivés dans les vues concernées. Fermer puis rouvrir l'édition avant l'enregistrement ne doit pas écrire de données.
