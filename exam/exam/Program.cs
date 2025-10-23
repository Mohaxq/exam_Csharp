namespace exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Subject subject = new Subject();
            subject.SetSubjectInfo(101, "Mathematics", "Practical Exam");
            subject.DisplaySubjectInfo();
            PracticalExam practicalExam = new PracticalExam("2:00", 5, "Lab Room 1");
            practicalExam.StartExam();
            Question[] question = new Question[5];
            //write questions
            question[0] = new Question("What is 5 + 3?", "A. 6\nB. 7\nC. 8\nD. 9", 2);
            question[1] = new Question("What is 10 - 4?", "A. 5\nB. 6\nC. 7\nD. 8", 2);
            question[2] = new Question("What is 2 * 3?", "A. 5\nB. 6\nC. 7\nD. 8", 2);
            question[3] = new Question("What is 12 / 4?", "A. 2\nB. 3\nC. 4\nD. 5", 2);
            question[4] = new Question("What is 9 + 1?", "A. 9\nB. 10\nC. 11\nD. 12", 2);
            string [] ans = new string[] { "C", "B", "B", "B", "B" };
            Answers[] answers = new Answers[ans.Length];

            Console.WriteLine(ans.Length);

            for (int i = 0; i < ans.Length; i++)
            {
                Console.WriteLine($"choose from A, B, C, D for question {i + 1} , {question[i]}");
                string userInput = Console.ReadLine();
                answers[i] = new Answers();
                
                answers[i].answerID = i + 1;
                answers[i].answerText = userInput;
            }
            double cnt = 0;
            double correct = question.Length;
            for (int i = 0; i < ans.Length; i++)
            {
                if(answers[i].answerText.Equals(ans[i], StringComparison.OrdinalIgnoreCase))
                {
                    cnt++;
                   
                }
            }
            Console.WriteLine($"your percentage is {cnt/ans.Length *100} %");

            FinalExam finalExam = new FinalExam("2", 7);
            finalExam.StartExam();
            Question[] questions = new Question[7];
            questions[0] = new Question("What is 2 + 2?", "A. 3\nB. 4\nC. 5\nD. 6", 2);
            questions[1] = new Question("What is the capital of France?", "A. Berlin\nB. Madrid\nC. Paris\nD. Rome", 2);
            questions[2] = new Question("What is the largest planet in our solar system?", "A. Earth\nB. Jupiter\nC. Saturn\nD. Mars", 2);
            questions[3] = new Question("Is 2 + 2 = 4?", "A. True\nB. False", 1);
            questions[4] = new Question("What is the boiling point of water?", "A. 90°C\nB. 100°C\nC. 110°C\nD. 120°C", 2);
            questions[5] = new Question("Is the sky blue?", "A. True\nB. False", 1);
            questions[6] = new Question("Is fire cold?", "A. True\nB. False", 1);
            Answers[] userAnswers = new Answers[questions.Length];
            for (int i = 0; i < questions.Length; i++)
            {
                questions[i].DisplayQuestionInfo();
                Console.Write("Your answer: ");
                userAnswers[i] = new Answers();
                userAnswers[i].answerText = Console.ReadLine();
            }
            string [] correctAnswers = new string[]
            {"B","C","B","A","B","A","B"};
            int score = 0;
            int cnte = 0;
            for (int i = 0; i < questions.Length; i++)
            {
                if (userAnswers[i].answerText.Equals(correctAnswers[i], StringComparison.OrdinalIgnoreCase))
                {
                    cnte++;
                    score += questions[i].GetMark();
                }

            }
            Console.WriteLine($"you answerd {cnte} correct");
            Console.WriteLine($"Your total score is: {score}");
            if (score >= 5)
            {
                Console.WriteLine("you passed!");
            }
            else
            {
                Console.WriteLine("you failed!");
            }
        }
    }
}
