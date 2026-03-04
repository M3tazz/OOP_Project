using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Models
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, Question[] questions)
            : base(time, questions)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine("=== Practical Exam ===");

            foreach (var question in Questions)
            {
                question.ShowQuestion();
                Console.WriteLine($"Right Answer: {question.RightAnswer.AnswerText}");
                Console.WriteLine();
            }
        }
    }
}
