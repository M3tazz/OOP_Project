using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Models
{
    public class TrueFalseQuestion : Question
    {
        public TrueFalseQuestion(string header, string body, int mark, bool correctAnswer)
            : base(header, body, mark)
        {
            // Initialize Answers
            AnswerList = new Answer[]
            {
                new Answer(1, "True"),
                new Answer(2, "False")
            };

            // Set Right Answer
            RightAnswer = correctAnswer ? AnswerList[0] : AnswerList[1];
        }

        public override void ShowQuestion()
        {
            Console.WriteLine(ToString());

            foreach (var answer in AnswerList)
            {
                Console.WriteLine(answer);
            }
        }
    }
}
