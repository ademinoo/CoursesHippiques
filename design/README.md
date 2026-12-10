# Maquette France Galop

Depuis la reprise fondée sur les cours, les formulaires utilisent des contrôles WinForms standards. Les dessins personnalisés et la barre de fenêtre simulée ont été retirés. La palette, le bandeau marine et la disposition liste/fiche restent présents. Les paragraphes suivants décrivent la référence initiale ; pour le code actuel, voir ../docs/Alignement_cours.md.

Référence : planche du groupe 4, fichier Figma `W2wU5K7W4bqRdHgik0Csnt`, page 1. Les neuf exports PNG du fichier Untitled.zip fourni le 9 décembre 2026 sont conservés sans modification dans `design/reference/`.

Écrans appliqués au lot Adem : connexion 1280 × 640, chevaux et entraîneurs en vue liste/fiche, ajout de cheval et dialogues secondaires. Les barres et composants sont dessinés en C# Windows Forms : aucune capture de la maquette n'est utilisée comme fond d'écran interactif.

Palette relevée sur les PNG : barre marine #08264F, panneau latéral/carte #F2F5F8, entêtes #EEF1F5, sélection #C9E0FF, action principale #005DBB. La navigation fait 200 pixels de large et la barre supérieure 34 pixels à la taille de référence.

Adaptations fonctionnelles : les listes présentent les données SQL réelles, pas les exemples figés de la maquette. La date de naissance est conservée à la création et l'âge est calculé ; l'interface affiche Naissance / âge sur une même ligne. Le libellé Galop correspond à Plat en base et Obstacles à Obstacle. Les actions des autres lots sont visibles mais désactivées tant qu'elles ne sont pas développées.

La fiche entraîneur montre ses chevaux ; le double clic ouvre la sélection correspondante dans la vue Chevaux. L'actualisation se fait avec F5 et après une opération réussie. La fiche de consultation reste en lecture seule jusqu'à l'intégration de la modification.

Le pictogramme de cheval est rendu avec le caractère de cavalier de Segoe UI Symbol. Le rendu exact des polices et des contrôles de date/liste peut varier selon le poste Windows et son échelle d'affichage.