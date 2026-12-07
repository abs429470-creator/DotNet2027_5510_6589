using Dal;
using System.Collections;
using System.Reflection;
using System.Text;

namespace BO;
internal static class Tool
{
    // function to print any object properties and values recursively
    public static string? ToStringProperty<T>(this T obj)
    {
        if (obj is null) return "null";

        Type type = obj.GetType();

        if (type.IsPrimitive || type.IsEnum || type == typeof(string) || type == typeof(decimal)
           || type == typeof(DateTime) || type == typeof(DateTimeOffset) || type == typeof(TimeSpan)
           || type == typeof(Guid))
            return obj is DateTime dt ? dt.ToString("dd/MM/yyyy HH:mm") : obj.ToString() ?? "null";
        if (obj is IEnumerable collection)
            return "[ " + string.Join(", ", collection.Cast<object>().Select(x => x.ToStringProperty())) + " ]";

        return "{ " + string.Join(", ", type.GetProperties(BindingFlags.Public | BindingFlags.Instance)
            .Where(p => p.CanRead && p.GetIndexParameters().Length == 0)
            .Select(p =>
            {
                try { return $"p.Name: {p.GetValue(obj).ToStringProperty()}"; }
                catch { return "null"; }
            })
            .Where(pair => pair != null)) + " }";
    }
    // Convert DO to BO
    public static BO.Answer ToBO(this DO.Answer doAnswer) => new()
    {
        answerId = doAnswer.answerId,
        questionId = doAnswer.questionId,
        content = doAnswer.content,
        correctAnswer = false // נקבע ב-QuestionImplementation לפי CorrectAnswerId
    };

    public static BO.Question ToBO(this DO.Question doQuestion, IEnumerable<DO.Answer> doAnswers) => new()
    {
        questionId = doQuestion.questionId,
        questionType = (BO.questionType)doQuestion.questionType,
        content = doQuestion.content,
        isCorect = doQuestion.isCorect,
        answers = doAnswers.Where(a => a.questionId == doQuestion.questionId).Select(a => 
        {
            var boAnswer = a.ToBO();
            boAnswer.correctAnswer = a.questionId == doQuestion.isCorect;
            return boAnswer;
        }).ToList()
    };

    public static BO.QuestionExaminee ToBO(this DO.QuestionExaminee doQuestionExaminee) => new()
    {
        questionId = doQuestionExaminee.questionId,
        examineeAnswerId = doQuestionExaminee.examineeAnswerId
    };

    public static BO.Test ToBO (this DO.Test doTest)=> new()
    {
        testId = doTest.testId,
        testType = (BO.testType)doTest.testType,
        dateOfTest = doTest.dateOfTest,
        count = doTest.count
    };

    public static BO.Student ToBO(this DO.Students doStudent) => new()
    {
        studentId = doStudent.studentId,
        studentName = doStudent.studentName,
        testId = doStudent.testId,
        mark = doStudent.mark
        // אין QuestionForStudents ב-DO – הוא נבנה רק בזמן בחינה
    };

    // Convert BO to DO
    public static DO.Answer ToDO(this BO.Answer boAnswer) => new()
    {
        answerId = boAnswer.answerId,
        questionId = boAnswer.questionId,
        content = boAnswer.content
    };

    public static DO.Question ToDO(this BO.Question boQuestion) => new()
    {
        questionId = boQuestion.questionId,
        questionType = (DO.questionType)boQuestion.questionType,
        content = boQuestion.content,
        isCorect = boQuestion.isCorect
    };

    public static DO.QuestionExaminee ToDO(this BO.QuestionExaminee boQuestionExaminee,int studentId,int testId) => new()
    {
         studentId=studentId,
         testId=testId,
        questionId = boQuestionExaminee.questionId,
        examineeAnswerId = boQuestionExaminee.examineeAnswerId
         
    };

    public static DO.Test ToDO(this BO.Test boTest) => new()
    {
        testId = boTest.testId,
        testType = (DO.testType)boTest.testType,
        dateOfTest = boTest.dateOfTest,
        count = boTest.count
    };

    public static DO.Students ToDO(this BO.Student boStudent) => new()
    {
        studentId = boStudent.studentId,
        studentName = boStudent.studentName,
        testId = boStudent.testId,
        mark = boStudent.mark
    };

    //halp fanctions
   
}
