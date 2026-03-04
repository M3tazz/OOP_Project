using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Models
{
    public class FinalExam : Exam
    {
        public FinalExam(int time, Question[] questions)
            : base(time, questions)
        {
        }

        public override void ShowExam()
        {
            Console.WriteLine("=== Final Exam ===");
            int totalMarks = 0;

            foreach (var question in Questions)
            {
                question.ShowQuestion();
                Console.WriteLine();
                totalMarks += question.Mark;
            }

            Console.WriteLine($"Total Grade: {totalMarks}");
        }
    }
}
