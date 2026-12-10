# Validation du lot Adem du sprint 2

Campagne historique : après la reprise pédagogique, voir Alignement_cours.md et les résultats du 10 décembre pour le code actuel.

Campagne du 9 décembre 2026 sur `localhost`, base `courses_hippiques`, application .NET Framework 4.8. Les deux scripts fournis ont été exécutés sur une base neuve avant la campagne.

## Résultats

- Compilation Debug de la solution : réussie.
- Campagne SQL et métier : 49 contrôles réussis, aucun échec.
- Campagne d'interface additionnelle : 6 contrôles réussis, aucun échec.
- Affichage inspecté des fenêtres connexion, accueil et ajout de cheval : aucun chevauchement ni champ coupé dans les captures examinées.
- Les fiches temporaires ont été supprimées à la fin. Effectifs après tests : 5 propriétaires, 4 entraîneurs, 6 jockeys, 12 chevaux, 6 courses, 23 engagements, 4 comptes.

## Comportements contrôlés

Les connexions gestionnaire, administrateur et consultant fonctionnent. Les identifiants absents, vides ou trop longs, les mauvais mots de passe, les comptes inactifs, les rôles inconnus, les hachages mal formés et une tentative d'injection sont refusés.

Les DAO lisent les données SQL réelles. Un cheval valide reçoit une identité SQL ; sa naissance, ses parents, ses caractéristiques et les références sélectionnées sont relues et vérifiées. Les apostrophes, accents et propriétaires homonymes conservent leurs bonnes clés. Les champs invalides et références inexistantes ne créent aucune ligne.

Un entraîneur temporaire libre est supprimé. Un entraîneur utilisé est protégé par le service et par la clé étrangère SQL. Une seconde suppression d'une ligne disparue est signalée. Le consultant ne peut pas appeler les services d'écriture. La déconnexion et la désactivation d'un compte empêchent les appels ultérieurs aux services.

Une base cible absente est traduite en erreur applicative. Le formulaire signale les champs manquants et les connexions refusées, efface le secret après tentative et ouvre l'accueil après succès. La fermeture de l'accueil détruit la session. Le formulaire cheval charge les références et une annulation n'insère rien. La fiche de Pascal Lagardère présente quatre chevaux ; le double clic sélectionne la bonne fiche cheval. La confirmation personnalisée propose Annuler par défaut.

## Limites de cette validation

Ce bilan couvre les six points demandés pour le lot Adem. Il ne valide pas les fonctionnalités des autres membres ni les 64 scénarios du cahier global. Les confirmations natives de suppression et de succès restent à parcourir lors de la recette manuelle de l'équipe ; le service de suppression, l'ajout et leur persistance sont couverts par la campagne automatisée.

La configuration utilise une connexion Windows et la confiance dans le certificat SQL local de développement. Les droits effectifs dépendent de l'identité Windows du poste qui lance l'application. La campagne utilise un seul utilisateur rédacteur à la fois ; elle ne prétend pas résoudre les modifications simultanées d'une même fiche des futurs lots.

## Rejouer

Exécuter `scripts/Test-Adem.ps1`, puis la commande de tests d'interface donnée dans le README principal. Les résultats détaillés et captures sont recréés dans `work/recette-adem/`, exclus de Git. Les tests nécessitent une base de développement et ne doivent pas être exécutés sur une base de production.
## Alignement sur la maquette

Les quatre écrans du lot reprennent les exports Figma conservés dans design/reference. Les captures comparées sont régénérées sans données temporaires via le mode --captures. La navigation latérale, les fiches et les dialogues de confirmation utilisent le thème France Galop commun. Les adaptations liées aux données et aux fonctions des autres lots sont détaillées dans design/README.md.
