using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Question
    {
        public Question()
        {
            Header = "Default Header";
            body = "Default Body";
            mark = 0;
        }

        string Header { get; set; }
        string body { get; set; }
        long mark { get; set; }

        public  Question(string header, string body, long mark)
        {
            Header = header;
            this.body = body;
            this.mark = mark;
        }
        public void DisplayQuestionInfo()
        {
            Console.WriteLine($"Header: {Header}");
            Console.WriteLine($"Body:\n{body}");
            Console.WriteLine($"Mark: {mark}");
        }

        public int GetMark()
        {
            return (int)mark;
        }
        override public string ToString()
        {
            return $"{Header}\n{body}\nMark: {mark}";
        }
    }
}
