using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Final : Question
    {
        bool corrected { get; set; }
        char MCQ { get; set; }

        public void startFinalExam()
        {
            Console.WriteLine("Final exam starts now");
        }
    }
}
