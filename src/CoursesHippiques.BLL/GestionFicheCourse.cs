using System;
using System.Collections.Generic;
using CoursesHippiques.BO;
using CoursesHippiques.DAL;

namespace CoursesHippiques.BLL
{
    public class GestionFicheCourse
    {
        // REPERE E08 - LISTE - Le droit de lecture suffit pour consulter les courses.
        public static List<Course> ListerCourses()
        {
            // Une session est obligatoire. Le consultant peut aussi lire la liste.
            GestionUtilisateurs.ExigerAcces(false);
            List<Course> courses = CourseDAO.Lister();
            return courses;
        }

        public static Course RechercherCourse(int id)
        {
            GestionUtilisateurs.ExigerAcces(false);
            if (id <= 0)
                throw new ArgumentException("Indique un code de course positif.");
            Course course = CourseDAO.Rechercher(id);
            if (course == null)
                throw new ArgumentException("Aucune course ne correspond à ce code.");
            return course;
        }

        // REPERE X08 - AJOUT - Une nouvelle course arrive sans code attribué ni résultat.
        public static int AjouterCourse(Course course)
        {
            GestionUtilisateurs.ExigerAcces(true);
            if (course == null || course.Id != 0 || course.ArriveeDefinitive)
                throw new ArgumentException("Renseigne une nouvelle course sans code ni résultat.");
            return CourseDAO.Ajouter(Valider(course));
        }

        // REPERE A97 - MODIFICATION - Vérifie le droit d’écriture, le code et le nombre de lignes modifiées.
        public static void ModifierCourse(Course course)
        {
            GestionUtilisateurs.ExigerAcces(true);
            if (course == null || course.Id <= 0)
                throw new ArgumentException("Sélectionne la course à modifier.");
            if (CourseDAO.Modifier(Valider(course)) != 1)
                throw new ArgumentException("Modification impossible. Vérifie que la course existe, que son arrivée reste ouverte et que ses conditions respectent les engagements.");
        }

        // Les deux modes de saisie appliquent les mêmes règles.
        // REPERE C03 - COMMUN - Contrôle les textes, les conditions et les montants avant écriture.
        private static Course Valider(Course course)
        {
            if (string.IsNullOrWhiteSpace(course.Libelle) || course.Libelle.Trim().Length > 100)
                throw new ArgumentException("Renseigne le libellé de la course (100 caractères maximum).");
            if (string.IsNullOrWhiteSpace(course.Hippodrome) || course.Hippodrome.Trim().Length > 100)
                throw new ArgumentException("Renseigne l’hippodrome (100 caractères maximum).");
            if (course.DateCourse == DateTime.MinValue)
                throw new ArgumentException("Renseigne la date de la course.");
            if (course.MaximumChevaux < 0 || course.MaximumChevaux > 999 || course.AgeMax < 0 || course.AgeMax > 999)
                throw new ArgumentException("Les limites doivent être comprises entre 0 et 999 ou laissées vides.");
            if (course.Sexe != null && course.Sexe != "mâle" && course.Sexe != "femelle" && course.Sexe != "les deux")
                throw new ArgumentException("Choisis un sexe dans la liste.");
            decimal[] montants = { course.Allocation1, course.Allocation2, course.Allocation3,
                course.Allocation4, course.Allocation5 };
            for (int i = 0; i < montants.Length; i++)
            {
                decimal montant = montants[i];
                if (montant < 0 || montant > 9999999999.99m || decimal.Round(montant, 2) != montant)
                    throw new ArgumentException("Allocation de la place " + (i + 1) + " incorrecte. Saisis de 0 à 9 999 999 999,99 € avec deux décimales maximum.");
            }
            return new Course(course.Id, course.Libelle.Trim(), course.DateCourse, course.Hippodrome.Trim(),
                course.MaximumChevaux, course.AgeMax, course.Sexe, course.Allocation1, course.Allocation2,
                course.Allocation3, course.Allocation4, course.Allocation5);
        }
    }
}
