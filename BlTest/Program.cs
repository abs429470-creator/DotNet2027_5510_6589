namespace BlTest;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;

internal class Program
{
    private static readonly BlApi.IBl s_bl = BlApi.Factory.Get();

    private static void Main()
    {
        DalTest.Initialization.Initialize();
      
        Console.WriteLine("=== test ===");

        while (true)
        {
            try
            {
                Console.Write("press id:out 0 ");
                string? input = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(input))
                {
                    Console.WriteLine("is null or empty.");
                    continue;
                }

                if (!long.TryParse(input, out long typedId))
                {
                    Console.WriteLine("invalid input.");
                    continue;
                }

                if (typedId == 0)
                    break;

                if (typedId > int.MaxValue)
                {
                    Console.WriteLine($"invalid input.");
                    continue;
                }

                int studentId = (int)typedId;

                BO.Student? student = s_bl.Student.Read(studentId);
                if (student is null)
                {
                    Console.WriteLine("stuent not found.");
                    continue;
                }

                Console.WriteLine($"hello {student.studentName}");
                RunStudentExam(student);
            }
            catch (BO.BlException ex)
            {
                Console.WriteLine($"eror: {ex.Message}");
                if (ex.InnerException is not null)
                    Console.WriteLine($"details: {ex.InnerException.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"unexpected error: {ex.Message}");
            }

            Console.WriteLine();
            Console.Write("to proceed to another student? (y/n): ");
            string? again = Console.ReadLine()?.Trim().ToLower();
            if (again != "y")
                break;

            Console.WriteLine();
            Console.WriteLine("=== tests ===");
        }

        Console.WriteLine("goodbye.");
    }

    private static void RunStudentExam(BO.Student student)
    {
        List<BO.Test> pendingTests = GetPendingTests(student);

        if (pendingTests.Count == 0)
        {
            Console.WriteLine("there are no pending tests.");
            return;
        }

        Console.WriteLine("the tests you need to take:");
        foreach (BO.Test test in pendingTests)
            Console.WriteLine($"  test {test.testId} | type: {test.testType} | date: {test.dateOfTest:dd/MM/yyyy} | questions: {test.count}");

        Console.Write("choose a test number : ");
        if (!int.TryParse(Console.ReadLine()?.Trim(), out int chosenTestId))
        {
            Console.WriteLine("invalid input.");
            return;
        }

        BO.Test? chosenTest = pendingTests.FirstOrDefault(t => t.testId == chosenTestId);
        if (chosenTest is null)
        {
            Console.WriteLine("the chosen test is not in the list .");
            return;
        }

        student.testId = chosenTest.testId;

        List<BO.Question> questions = s_bl.Student.StartTest(student);
        List<BO.QuestionExaminee> answers = new();

        Console.WriteLine($"\nthe test is starting — {questions.Count} questions.\n");

        for (int i = 0; i < questions.Count; i++)
        {
            BO.Question q = questions[i];
            Console.WriteLine($"question {i + 1}: {q.content}");

            if (q.answers is null || q.answers.Count == 0)
            {
                Console.WriteLine("  (there are no answers for this question — proceeding)");
                continue;
            }

            foreach (BO.Answer a in q.answers)
                Console.WriteLine($"  [{a.answerId}] {a.content}");

            Console.Write("  choose an answer number: ");
            bool parsed = int.TryParse(Console.ReadLine()?.Trim(), out int answerId);
            bool answerExists = parsed && q.answers.Any(a => a.answerId == answerId);

            if (!answerExists)
                Console.WriteLine("  invalid answer id — the answer will be ignored.");

            answers.Add(new BO.QuestionExaminee
            {
                questionId = q.questionId,
                examineeAnswerId = answerExists ? answerId : 0
            });
        }

        student.questionExaminees = answers;
        s_bl.Student.CheckTest(student);

        BO.Student? refreshed = s_bl.Student.Read(student.studentId);
        Console.WriteLine($"\nthe test has ended. your grade : {refreshed?.mark ?? 0}");
    }

    private static List<BO.Test> GetPendingTests(BO.Student student)
    {
        // מתודות הרחבה בשירשור
        return s_bl.Student.GetTestsForStudent(student.studentId);
    }
}