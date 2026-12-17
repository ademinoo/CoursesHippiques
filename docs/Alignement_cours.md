# Reprise du lot Adem à partir des cours

## Cadre

Cette reprise concerne le lot Adem uniquement. Les fonctions Axel déjà intégrées sont conservées ; leurs appels à la connexion, à la BLL et aux composants partagés restent adaptés pour compiler. Le formulaire propre à Axel reprend son organisation précédente.

Cette reprise adapte le style de programmation au niveau deuxième année BTS SIO SLAM et aux exemples fournis. Les fonctions métier du sprint ne changent pas. Les fichiers PDF sont des références pédagogiques : les commandes de démonstration de leurs exemples, notamment DROP DATABASE, ne sont pas exécutées sur la base du projet.

Références étudiées : TP ADO.NET & SQL Server, TP Développement en couches, cours ADO.NET, chapitre Découverte application Windows, cours Héritage et photographie du schéma des quatre couches.

| Support | Application dans le projet |
| --- | --- |
| TP couches, pages 7–8 | ConnexionBD : instance partagée, chaîne de connexion, ouverture et fermeture |
| TP couches, pages 9–12 | DAO avec méthodes de lecture/écriture et BLL appelant directement ces méthodes |
| TP couches, pages 14–15 | App.config et transmission de la chaîne GUI → BLL → DAL |
| TP couches, pages 16–17 | Listes d'objets BO, colonnes et DataSource des DataGridView |
| TP ADO.NET, pages 3–4 | SqlCommand, ExecuteReader, boucle Read et SqlParameter |
| Chapitre Windows, événements et boîtes de dialogue | Méthodes Click nommées, ShowDialog, MessageBox, contrôles standards |
| Héritage | Personne et ses classes dérivées, constructeurs et base(...) |

Le cours présente une organisation ; ce n'est pas une obligation de reproduire chaque ligne de l'exemple. Les requêtes paramétrées sont conservées : elles sont bien expliquées dans le TP ADO.NET, même si d'autres exemples du TP couches concatènent les valeurs.

## Ce qui a été simplifié

- `FabriqueConnexion` est remplacée par `ConnexionBD`, sur l'organisation du TP. Chaque DAO ferme la connexion dans finally, y compris si une requête échoue.
- `AuthentificationService` est remplacé par `GestionUtilisateurs`, avec méthodes statiques comme `GestionUtilisateurs` dans le TP.
- `ServicesApplication` est supprimé : aucun objet de composition ou ensemble de DAO n'est passé aux constructeurs des formulaires.
- Sur `main`, `GestionFicheCheval` gère les chevaux et `GestionFicheEntraineur` gère les entraîneurs ainsi que la lecture des propriétaires. `GestionFicheCourse` gère les courses.
- Les exceptions personnalisées et le wrapper générique `AccesDonnees.Executer` sont retirés. Les contrôles utilisent ArgumentException/UnauthorizedAccessException et les erreurs SQL sont affichées sobrement par la GUI.
- Les événements utilisent des méthodes nommées. Les fonctions anonymes, LINQ, dictionnaires et appels async/await ont été retirés du code applicatif.
- Les types des variables sont explicites, les instructions réparties sur plusieurs lignes, les fichiers projets remis en forme.
- Les contrôles dessinés avec OnPaint, les chemins graphiques et les appels user32 sont retirés. La maquette garde sa palette, son bandeau et sa navigation avec Label, Panel, Button, TextBox, ComboBox et DataGridView standards. La barre de fenêtre native Windows réapparaît.
- La journalisation technique et les événements globaux d'erreur ajoutés précédemment sont retirés.

Le code applicatif simplifié est dans `src`. Le programme de recette dans `tests` reste un outil de vérification séparé : il utilise notamment la réflexion pour piloter des contrôles et ne fait pas partie des fonctions métier à présenter comme un exemple de cours.

## Fichiers à expliquer : Adem

1. BO : Utilisateur représente le compte lu ; SessionUtilisateur conserve l'identité et le rôle de la personne connectée, sans mot de passe.
2. DAL/ConnexionBD : reçoit la configuration, crée et ouvre la connexion SQL. CloseConnexion la ferme.
3. DAL/UtilisateurDAO : SELECT paramétré sur l'identifiant ; ExecuteReader lit la ligne et construit un Utilisateur, ou renvoie null.
4. BLL/GestionUtilisateurs : vérifie les saisies, le compte actif, le rôle et le hachage ; crée la session. ExigerAcces vérifie lecture ou écriture. Deconnecter vide la session.
5. DAL/ProprietaireDAO : retourne une List<Proprietaire>. La ComboBox affiche Libelle, utilise SelectedValue pour le présélectionner par Id et fournit l’objet Proprietaire via SelectedItem. Le même principe s’applique à Entraineur.
6. BLL/GestionFicheCheval.AjouterCheval : vérifie les champs et les références, puis appelle ChevalDAO.Ajouter. Le code est généré par SQL Server et renvoyé par OUTPUT INSERTED.
7. BLL/GestionFicheEntraineur.SupprimerEntraineur : vérifie les droits et l'absence de chevaux, puis appelle le DELETE paramétré. La clé étrangère SQL protège également l'association.
8. GUI : FrmConnexion, FrmAccueil et FrmCheval relient les saisies et événements aux méthodes BLL, sans requête SQL dans les formulaires.

## Exemple Adem à présenter

```text
Clic sur Enregistrer dans FrmCheval
  → création d’un objet Cheval avec les champs saisis et les objets Proprietaire et Entraineur sélectionnés
  → GestionFicheCheval.AjouterCheval(cheval)
  → contrôles des droits, des valeurs et des références
  → ChevalDAO.Ajouter(cheval)
  → INSERT paramétré avec cheval.Proprietaire.Id et cheval.Entraineur.Id
  → récupération de l'identifiant généré
  → fermeture du formulaire et actualisation de la liste
```

La suppression présentée dans le lot Adem est celle d'un **entraîneur sans cheval**. La modification d'entraîneur et la suppression de cheval appartiennent au lot Axel et ne font pas partie de cette explication.

## Choix nécessaires qui ne viennent pas directement de ces cours

Le sujet du projet exige une authentification avec mot de passe haché. Les comptes SQL déjà fournis utilisent PBKDF2-SHA256 : VerificateurMotDePasse conserve donc cette vérification dans une méthode isolée. Les cours transmis n'enseignent pas cet algorithme ; il ne faut pas prétendre le contraire. Le remplacer par du texte clair ou par une comparaison directe casserait les comptes existants et la consigne de hachage.

Les rôles, comptes actifs et protections des relations viennent des spécifications du projet. Les comptages et identifiants créés sont lus avec ExecuteReader et Read, comme les lectures des cours. Les modifications et suppressions utilisent ExecuteNonQuery. Les using et finally assurent la libération des ressources lors d'un retour anticipé ou d'une erreur.

L'exécution est désormais synchrone, comme les exemples des TP. Une connexion SQL ou le calcul du hachage peut bloquer brièvement la fenêtre ; aucun traitement en arrière-plan n'est introduit.

Ce guide reste consacré au lot Adem. Le lot Enzo a ensuite été récupéré sur GitHub (commit 9b3149d, fusion 06660f5) : ajout d'entraîneur et modification de cheval. Ses appels ont été raccordés à l'organisation locale sans changer le schéma SQL.

[Guide des trois lots et des corrections du sprint 3](Guide-equipe-Sprints-2-3.pdf)
