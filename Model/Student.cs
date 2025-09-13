using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P01_StudentSytem.Model
{
    public class Student
    {
        public int StudentId { get; set; }
        public DateOnly? BirthDay { get; set; }
        [Unicode , MaxLength(100)]
        public string Name { get; set; }
        public string PhoneNumber { get; set; }
        public DateTime RegisteredOn { get; set; }
        public ICollection<HomeWork> HomeWorks{ get; set; } = new List<HomeWork>();
        public ICollection<StudentCourse> StudentCourses{ get; set; } = new List<StudentCourse>();

    }
}
