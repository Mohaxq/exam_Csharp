using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class FinalExam : Exam
    {
        
        public FinalExam() : base()
        {
            
        }
        public FinalExam(string examTime, int examNumberOfQ) : base(examTime, examNumberOfQ)
        {  
        }
        public override void StartExam()
        {
            Console.WriteLine("Final exam starts now");
            base.StartExam();

        }
    }
}
