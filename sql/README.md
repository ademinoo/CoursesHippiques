# Base SQL Server

Les scripts sont issus des annexes A et B du dossier technique du groupe 4. Ils ont été exécutés sur la base locale neuve `courses_hippiques` le 9 décembre 2026.

Sur un autre poste : se connecter à une instance SQL Server 2019 minimum, choisir un environnement de développement dédié, puis exécuter `01_Creation_courses_hippiques.sql` et `02_Jeu_essai_courses_hippiques.sql` dans cet ordre. La création refuse une base contenant déjà des tables ; le chargement exige des tables neuves. Ne pas supprimer une base existante pour contourner ces protections.

Effectifs initiaux : 5 propriétaires, 4 entraîneurs, 6 jockeys, 12 chevaux, 6 courses, 23 engagements et 4 comptes.

Configuration de l'application : `src/CoursesHippiques.GUI/App.config`. La connexion fournie utilise `localhost` et l'identité Windows du processus. Chaque poste doit disposer des droits SQL nécessaires sur sa base. Ne pas versionner de secret de déploiement.

Les comptes admin, gestionnaire1 et consultant1 sont actifs ; ancien_user est inactif. Le secret fictif de démonstration est indiqué dans le README principal. Les données SQL contiennent uniquement des hachages PBKDF2.
