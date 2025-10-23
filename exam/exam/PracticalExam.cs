using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class PracticalExam : Exam
    {
        string practicalExamLocation { get; set; }
        public PracticalExam() : base()
        {
            practicalExamLocation = "Unknown";
        }
        public PracticalExam(string examTime, int examNumberOfQ, string location) : base(examTime, examNumberOfQ)
        {
            practicalExamLocation = location;
        }
        public override void StartExam()
        {
            Console.WriteLine("Practical exam starts now");
            Console.WriteLine($"Location: {practicalExamLocation}");
            base.StartExam();
        }
    }
}
