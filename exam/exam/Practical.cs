using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Practical : Question
    {
        char MCQ { get; set; }

        public void startPracticalExam()
        {
            Console.WriteLine("Practical exam starts now");
        }
    }
}
