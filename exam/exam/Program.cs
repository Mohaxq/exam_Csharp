namespace exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            /*Subject subject = new Subject();
            subject.SetSubjectInfo(101, "Mathematics", "Practical Exam");
            subject.DisplaySubjectInfo();
            PracticalExam practicalExam = new PracticalExam("2:00", 30, "Lab Room 1");
            practicalExam.StartExam();
            string[] ans = new string[] { "A", "B", "C", "D", "A", "B", "C", "D", "A", "B", "C", "D", "A", "B", "C", "D", "A", "B", "C", "D", "A", "B", "C", "D", "A", "B", "C", "D","A","C"};
            Answers[] answers = new Answers[ans.Length];

            Console.WriteLine(ans.Length);

            for (int i = 0; i < ans.Length; i++)
            {
                answers[i] = new Answers();
                Console.WriteLine($"choose from A, B, C, D for question {i + 1}");
                string userInput = Console.ReadLine();
                answers[i] = new Answers();
                
                answers[i].answerID = i + 1;
                answers[i].answerText = userInput;
            }
            int cnt = 0;
            int corrct = ans.Length;
            for (int i = 0; i < ans.Length; i++)
            {
                if (answers[i].answerText == ans[i])
                {
                    Console.WriteLine($"{answers[i].answerText} correct");
                    cnt++;
                }
            }
            Console.WriteLine($"your percentage is{cnt/ans.Length *100}");*/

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
            int cnt = 0;
            for (int i = 0; i < questions.Length; i++)
            {
                if (userAnswers[i].answerText.Equals(correctAnswers[i], StringComparison.OrdinalIgnoreCase))
                {
                    cnt++;
                    score += questions[i].GetMark();
                }

            }
            Console.WriteLine($"you answerd {cnt} correct");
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
