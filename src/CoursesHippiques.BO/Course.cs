using System;

namespace CoursesHippiques.BO
{
    public class Course
    {
        public int Id { get; private set; }
        public string Libelle { get; private set; }
        public DateTime DateCourse { get; private set; }
        public string Hippodrome { get; private set; }
        public int? MaximumChevaux { get; private set; }
        public int? AgeMax { get; private set; }
        public string Sexe { get; private set; }
        public decimal Allocation1 { get; private set; }
        public decimal Allocation2 { get; private set; }
        public decimal Allocation3 { get; private set; }
        public decimal Allocation4 { get; private set; }
        public decimal Allocation5 { get; private set; }
        public bool ArriveeDefinitive { get; private set; }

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
