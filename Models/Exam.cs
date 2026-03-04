using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Models
{
    public abstract class Exam : ICloneable
    {
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[] Questions { get; set; }

        protected Exam(int time, Question[] questions)
        {
            Time = time;
            Questions = questions ?? throw new ArgumentNullException(nameof(questions));
            NumberOfQuestions = Questions.Length;
        }

        // Abstract method (Polymorphism)
        public abstract void ShowExam();

        // Deep clone
        public virtual object Clone()
        {
            var clonedQuestions = Questions.Select(q => (Question)q.Clone()).ToArray();
            var clone = (Exam)this.MemberwiseClone();
            clone.Questions = clonedQuestions;
            return clone;
        }
    }
}
