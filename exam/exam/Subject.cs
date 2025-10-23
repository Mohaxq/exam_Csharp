using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Subject : Exam
    {
        long subjectID { get; set; }
        string subjectName { get; set; }
        string examOfSubject { get; set; }

        public void SetSubjectInfo(long id, string name, string exam)
        {
            subjectID = id;
            subjectName = name;
            examOfSubject = exam;
        }
        public void DisplaySubjectInfo()
        {
            Console.WriteLine($"Subject ID: {subjectID}, Subject Name: {subjectName}, Exam: {examOfSubject}");
        }
    }
}
