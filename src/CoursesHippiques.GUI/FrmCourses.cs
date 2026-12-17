using System;
using System.Collections.Generic;
using System.Windows.Forms;
using CoursesHippiques.BLL;
using CoursesHippiques.BO;

namespace CoursesHippiques.GUI
{
    public partial class FrmCourses : Form
    {
        public FrmCourses()
        {
            InitializeComponent();
        }

        private void Courses_Affiche(object sender, EventArgs e)
        {
            if (DesignMode == false)
            {
                ChargerCourses();
            }
        }

        private void Actualiser_Click(object sender, EventArgs e)
        {
            ChargerCourses();
        }

        private void Fermer_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void ChargerCourses()
        {
            try
            {
                // La BLL verifie la session puis demande les courses a la DAL.
                List<Course> courses = GestionFicheCourse.ListerCourses();
                grilleCourses.Rows.Clear();

                // Ajoute une ligne dans la grille pour chaque course.
                foreach (Course course in courses)
                {
                    string arrivee = "Non";
                    if (course.ArriveeDefinitive)
                    {
                        arrivee = "Oui";
                    }

                    grilleCourses.Rows.Add(course.Id, course.Libelle,
                        course.DateCourse.ToString("dd/MM/yyyy"), course.Hippodrome,
                        course.MaximumChevaux, course.AgeMax, course.Sexe,
                        course.Allocation1.ToString("N2"), course.Allocation2.ToString("N2"),
                        course.Allocation3.ToString("N2"), course.Allocation4.ToString("N2"),
                        course.Allocation5.ToString("N2"), arrivee);
                }
                compteur.Text = courses.Count + " course(s)";
            }
            catch (Exception erreur)
            {
                // Retire les anciennes lignes pour ne pas afficher une liste perimee.
                grilleCourses.Rows.Clear();
                compteur.Text = "Chargement impossible";
                ErreursInterface.Afficher(this, erreur);
                if (erreur is UnauthorizedAccessException)
                {
                    Close();
                }
            }
        }
    }
}
