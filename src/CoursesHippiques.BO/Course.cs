using System;

namespace CoursesHippiques.BO
{
    public class Course
    {
        public int Id { get; set; }
        public string Libelle { get; set; }
        public DateTime Date { get; set; }
        public string Hippodrome { get; set; }

        public int? NbMaxChevaux { get; set; }
        public int? AgeMax { get; set; }
        public string Sexe { get; set; }
        public decimal Allocation1 { get; set; }
        public decimal Allocation2 { get; set; }
        public decimal Allocation3 { get; set; }
        public decimal Allocation4 { get; set; }
        public decimal Allocation5 { get; set; }
        public bool ArriveeDefinitive { get; set; }
    }
}
