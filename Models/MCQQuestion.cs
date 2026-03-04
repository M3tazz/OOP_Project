using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Models
{
    public class MCQQuestion : Question
    {
        public MCQQuestion(
            string header,
            string body,
            int mark,
            Answer[] answers,
            int correctAnswerId)
            : base(header, body, mark)
        {
            if (answers == null || answers.Length < 2)
                throw new ArgumentException("MCQ must have at least two answers.");

            AnswerList = answers;

            RightAnswer = Array.Find(AnswerList, a => a.AnswerId == correctAnswerId);

            if (RightAnswer == null)
                throw new ArgumentException("Correct answer ID is invalid.");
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
