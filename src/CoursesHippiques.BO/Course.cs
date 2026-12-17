using System;

namespace CoursesHippiques.BO
{
    // REPERE C05 - COMMUN - Une instance transporte la fiche entre les couches.
    public class Course
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public DateTime DateCourse { get; set; }
        public string Hippodrome { get; set; }
        public int? MaximumChevaux { get; set; }
        public int? AgeMax { get; set; }
        public string Sexe { get; set; }
        public decimal Allocation1 { get; set; }
        public decimal Allocation2 { get; set; }
        public decimal Allocation3 { get; set; }
        public decimal Allocation4 { get; set; }
        public decimal Allocation5 { get; set; }
        public bool ArriveeDefinitive { get; set; }

        public Course()
        {
        }

        public Course(int id, string libelle, DateTime dateCourse, string hippodrome,
            int? maximumChevaux, int? ageMax, string sexe, decimal allocation1, decimal allocation2,
            decimal allocation3, decimal allocation4, decimal allocation5, bool arriveeDefinitive = false)
        {
            Id = id;
            Libelle = libelle;
            DateCourse = dateCourse.Date;
            Hippodrome = hippodrome;
            MaximumChevaux = maximumChevaux;
            AgeMax = ageMax;
            Sexe = sexe;
            Allocation1 = allocation1;
            Allocation2 = allocation2;
            Allocation3 = allocation3;
            Allocation4 = allocation4;
            Allocation5 = allocation5;
            ArriveeDefinitive = arriveeDefinitive;
        }
    }
}
