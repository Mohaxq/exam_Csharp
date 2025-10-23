using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Exam : Question
    {
        string ExamTime { get; set; }
        int ExamNumberOfQ { get; set; }
        public Exam()
        {
            ExamTime = "00:00";
            ExamNumberOfQ = 0;
        }
        public Exam(string examTime, int examNumberOfQ)
        {
            ExamTime = examTime;
            ExamNumberOfQ = examNumberOfQ;
        }
        public virtual void StartExam()
        {
            
            Console.WriteLine($"you have {ExamTime} hours to solve {ExamNumberOfQ}");
            Console.WriteLine("good luck!");
        }
    }
}
