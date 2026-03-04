using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_Project.Models
{
    public abstract class Question : ICloneable, IComparable<Question>
    {
        public string Header { get; set; }
        public string Body { get; set; }
        public int Mark { get; set; }

        public Answer[] AnswerList { get; set; }
        public Answer RightAnswer { get; set; }

        // Constructor
        protected Question(string header, string body, int mark)
        {
            Header = header;
            Body = body;
            Mark = mark;
        }

        // Abstract Method (Polymorphism)
        public abstract void ShowQuestion();

        public override string ToString()
        {
            return $"{Header}\n{Body}\nMark: {Mark}";
        }

        // IComparable (compare by Mark)
        public int CompareTo(Question other)
        {
            if (other == null) return 1;
            return this.Mark.CompareTo(other.Mark);
        }

        // Deep Clone
        public virtual object Clone()
        {
            Question cloned = (Question)this.MemberwiseClone();

            if (AnswerList != null)
            {
                cloned.AnswerList = new Answer[AnswerList.Length];
                for (int i = 0; i < AnswerList.Length; i++)
                {
                    cloned.AnswerList[i] = (Answer)AnswerList[i].Clone();
                }
            }

            if (RightAnswer != null)
                cloned.RightAnswer = (Answer)RightAnswer.Clone();

            return cloned;
        }
    }
}
