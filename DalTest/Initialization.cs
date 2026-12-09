
using DO;
using DalApi;
using System;
using System.Collections.Generic;

namespace DalTest;

public static class Initialization
{
    public static IDal s_dal;

    // ---------------- CREATE TESTS ----------------

    public static void createTest()
    {
        s_dal.test.Create(new Test
        {
            testId = 10,
            testType = testType.MATH,
            dateOfTest = new DateTime(2027, 6, 15),
            count = 10
        });

        s_dal.test.Create(new Test
        {
            testId = 11,
            testType = testType.ENGLISH,
            dateOfTest = new DateTime(2027, 8, 23),
            count = 10
        });

        s_dal.test.Create(new Test
        {
            testId = 14,
            testType = testType.TECHNOLOGY,
            dateOfTest = new DateTime(2027, 6, 25),
            count = 10
        });
    }

    // ---------------- CREATE QUESTIONS ----------------

    private static List<List<int>> CreateQuestions(
        questionType type,
        (string content, string[] answers, int correctIndex)[] questions)
    {
        List<List<int>> allAnswerIds = new();

        foreach (var q in questions)
        {
            int questionId = s_dal.question.Create(new Question
            {
                questionId = 0,
                questionType = type,
                content = q.content,
                isCorect = 0
            });

            List<int> answerIds = new();

            for (int i = 0; i < q.answers.Length; i++)
            {
                int answerId = s_dal.answer.Create(new Answer
                {
                    answerId = 0,
                    questionId = questionId,
                    content = q.answers[i]
                });

                answerIds.Add(answerId);
            }

            s_dal.question.Update(new Question
            {
                questionId = questionId,
                questionType = type,
                content = q.content,
                isCorect = answerIds[q.correctIndex]
            });

            allAnswerIds.Add(answerIds);
        }

        return allAnswerIds;
    }

    public static List<List<int>> createMathQuestions()
    {
        return CreateQuestions(questionType.MATH, new[]
        {
            ("What is the square root of 144?",
                new[] { "10", "12", "14", "16" }, 1),

            ("Solve the equation: 3x + 6 = 15",
                new[] { "2", "3", "4", "5" }, 1),

            ("What is 15% of 200?",
                new[] { "15", "20", "30", "40" }, 2),

            ("What is Pi rounded to two decimal places?",
                new[] { "3.12", "3.14", "3.16", "3.18" }, 1),

            ("What is 7 multiplied by 8?",
                new[] { "48", "54", "56", "64" }, 2),

            ("What is 50 divided by 5?",
                new[] { "5", "10", "15", "20" }, 1),

            ("What is 9 squared?",
                new[] { "18", "72", "81", "99" }, 2),

            ("What is 25 + 37?",
                new[] { "52", "62", "72", "82" }, 1),

            ("What is 100 minus 46?",
                new[] { "44", "54", "64", "56" }, 1),

            ("What is 12 multiplied by 12?",
                new[] { "124", "132", "144", "154" }, 2)
        });
    }

    public static List<List<int>> createEnglishQuestions()
    {
        return CreateQuestions(questionType.ENGLISH, new[]
        {
            ("What is the past tense of the verb 'go'?",
                new[] { "Goed", "Went", "Gone", "Going" }, 1),

            ("Choose the correct sentence:",
                new[] { "She don't like coffee.",
                        "She doesn't likes coffee.",
                        "She doesn't like coffee.",
                        "She not like coffee." }, 2),

            ("What is a synonym for 'beautiful'?",
                new[] { "Ugly", "Pretty", "Angry", "Weak" }, 1),

            ("Complete: If I had more time, I ___ travel.",
                new[] { "will", "would", "am", "was" }, 1),

            ("What is the plural form of 'child'?",
                new[] { "Childs", "Childes", "Children", "Childrens" }, 2),

            ("Complete: He has lived here ___ 2020.",
                new[] { "For", "Since", "During", "From" }, 1),

            ("What does the word 'generous' mean?",
                new[] { "Kind and willing to give",
                        "Very angry",
                        "Extremely tired",
                        "Not interested" }, 0),

            ("What is the opposite of 'ancient'?",
                new[] { "Old", "Historic", "Modern", "Traditional" }, 2),

            ("Complete: They ___ dinner when I arrived.",
                new[] { "have", "were having", "are having", "has" }, 1),

            ("Choose the correct spelling:",
                new[] { "Enviroment", "Environement",
                        "Environment", "Envirenment" }, 2)
        });
    }

    public static List<List<int>> createTechnologyQuestions()
    {
        return CreateQuestions(questionType.TECHNOLOGY, new[]
        {
            ("What does CPU stand for?",
                new[] { "Central Processing Unit",
                        "Computer Personal Unit",
                        "Central Program Utility",
                        "Control Processing User" }, 0),

            ("Which data structure follows FIFO?",
                new[] { "Stack", "Queue", "Tree", "Graph" }, 1),

            ("What is the file extension of a C# source file?",
                new[] { ".java", ".cpp", ".cs", ".html" }, 2),

            ("What does RAM stand for?",
                new[] { "Read Access Memory",
                        "Random Access Memory",
                        "Run Active Memory",
                        "Rapid Application Memory" }, 1),

            ("Which protocol is used to secure websites?",
                new[] { "HTTP", "FTP", "HTTPS", "SMTP" }, 2),

            ("What does SQL stand for?",
                new[] { "Structured Query Language",
                        "Simple Question Language",
                        "System Query Logic",
                        "Standard Quick Language" }, 0),

            ("Which component is known as the brain of a computer?",
                new[] { "Monitor", "Keyboard", "CPU", "Mouse" }, 2),

            ("Which language is commonly used for web page styling?",
                new[] { "HTML", "CSS", "SQL", "C#" }, 1),

            ("What does HTML stand for?",
                new[] { "HyperText Markup Language",
                        "HighText Machine Language",
                        "HyperTool Modern Language",
                        "HomeText Markup Language" }, 0),

            ("Which of these is an operating system?",
                new[] { "Microsoft Word", "Windows",
                        "Google Chrome", "Visual Studio" }, 1)
        });
    }

    // ---------------- CREATE STUDENTS ----------------

    private static List<int> CreateStudents(
        int testId, int firstId, string[] names)
    {
        List<int> studentIds = new();

        for (int i = 0; i < names.Length; i++)
        {
            int id = firstId + i;

            s_dal.student.Create(new Students
            {
                studentId = id,
                studentName = names[i],
                testId = testId,
                mark = 0
            });

            studentIds.Add(id);
        }

        return studentIds;
    }

    public static void createStudent()
    {
        CreateStudents(10, 301111111, new[]
        {
            "John Smith",
            "Emma Johnson",
            "Michael Brown",
            "Sarah Davis",
            "David Wilson"
        });

        CreateStudents(11, 302222221, new[]
        {
            "James Miller",
            "Jessica Taylor",
            "Daniel Anderson",
            "Ashley Thomas",
            "Matthew Jackson"
        });

        CreateStudents(14, 305555551, new[]
        {
            "Justin Wright",
            "Rachel Scott",
            "Christian Green",
            "Lauren Baker",
            "Ethan Adams"
        });
    }

    // ---------------- CREATE EXAMINEE ANSWERS ----------------

    private static void CreateQuestionExaminees(
        int testId,
        List<int> studentIds,
        List<List<int>> answerIds)
    {
        for (int s = 0; s < studentIds.Count; s++)
        {
            for (int q = 0; q < answerIds.Count; q++)
            {
                // Each student can choose a different answer
                int selectedIndex = (s + q) % 4;

                s_dal.questionExaminee.Create(
                    new QuestionExaminee
                    {
                        questionId = GetQuestionId(answerIds[q][0]),
                        studentId = studentIds[s],
                        testId = testId,
                        examineeAnswerId = answerIds[q][selectedIndex]
                    });
            }
        }
    }

    private static int GetQuestionId(int answerId)
    {
        return s_dal.answer.Read(answerId)!.questionId;
    }

    // ---------------- INITIALIZE EVERYTHING ----------------

    public static void Initialize()
    {
        s_dal = DalApi.Factory.Get;

        createTest();

        List<List<int>> mathAnswers = createMathQuestions();
        List<List<int>> englishAnswers = createEnglishQuestions();
        List<List<int>> technologyAnswers = createTechnologyQuestions();

        List<int> mathStudents = CreateStudents(10, 301111111, new[]
        {
            "John Smith", "Emma Johnson", "Michael Brown",
            "Sarah Davis", "David Wilson"
        });

        List<int> englishStudents = CreateStudents(11, 302222221, new[]
        {
            "James Miller", "Jessica Taylor", "Daniel Anderson",
            "Ashley Thomas", "Matthew Jackson"
        });

        List<int> technologyStudents = CreateStudents(14, 305555551, new[]
        {
            "Justin Wright", "Rachel Scott", "Christian Green",
            "Lauren Baker", "Ethan Adams"
        });

        CreateQuestionExaminees(10, mathStudents, mathAnswers);
        CreateQuestionExaminees(11, englishStudents, englishAnswers);
        CreateQuestionExaminees(14, technologyStudents, technologyAnswers);
    }
}
