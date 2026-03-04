using OOP_Project.Models;

namespace OOP_Project
{
    class Program
    {
        static void Main(string[] args)
        {
            // new subject
            Subject oopSubject = new Subject(1, "Object Oriented Programming");

            // create questions
            Answer[] mcqAnswers = new Answer[]
            {
                new Answer(1, "Encapsulation"),
                new Answer(2, "Abstraction"),
                new Answer(3, "Polymorphism"),
                new Answer(4, "Inheritance")
            };

            MCQQuestion q1 = new MCQQuestion(
                header: "Q1",
                body: "Which concept allows multiple forms?",
                mark: 5,
                answers: mcqAnswers,
                correctAnswerId: 3
            );

            TrueFalseQuestion q2 = new TrueFalseQuestion(
                header: "Q2",
                body: "C# supports multiple inheritance.",
                mark: 3,
                correctAnswer: false
            );

            Question[] questions = new Question[] { q1, q2 };

            // final exam
            FinalExam finalExam = new FinalExam(time: 60, questions: questions);

            oopSubject.CreateExam(finalExam);

            // show exam
            Console.WriteLine(oopSubject);
            oopSubject.Exam.ShowExam();

            Console.WriteLine("\n===============\n");

            // practical exam
            PracticalExam practicalExam = new PracticalExam(time: 45, questions: questions);
            oopSubject.CreateExam(practicalExam);

            Console.WriteLine(oopSubject);
            oopSubject.Exam.ShowExam();

            Console.WriteLine("\n<=== End of Program ===");
        }
    }
}
