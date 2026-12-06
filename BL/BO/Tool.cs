using System.Collections;
using System.Reflection;
using System.Text;

namespace BO;
internal static class Tool
{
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
                try { return $"{p.Name: {p.GetValue(obj).ToStringProperty()}"; }
                catch { return "null"; }
            })
            .Where(pair => pair != null)) + " }";
    }

    public static BO.Answer ConverBlToDal(this DO.Answer ans)
    {
        if (ans is null) return null!;
        BO.Answer boAnswer = new BO.Answer();
        boAnswer.answerId = ans.answerId;
        boAnswer.questionId = ans.questionId;
        return boAnswer;
    }

    public static DO.Answer ConverDalToBl(this BO.Answer ans)
    {
        if (ans is null) return null!;
        DO.Answer doAnswer = new DO.Answer { 
            answerId = ans.answerId,
            questionId = ans.questionId,
            content = ans.content
        };
        return doAnswer;
    }

    //public static BO.QuestionExaminee ConverBlToDal(this DO.QuestionExaminee ques)
    //{
    //    if (ques is null) return null!;
    //    BO.QuestionExaminee boQuestion = new BO.QuestionExaminee();
    //    boQuestion.questionId = ques.questionId;
    //    boQuestion.answerId = ques.answerId;
    //    boQuestion.content = ques.content;
    //    boQuestion.isCorect = ques.isCorect;
    //    return boQuestion;
    //}

    //public static DO.QuestionExaminee ConverDalToBl(this BO.QuestionExaminee ques)
    //{
    //    if (ques is null) return null!;
    //    DO.QuestionExaminee doQuestion = new DO.QuestionExaminee
    //    {
    //        questionId = ques.questionId,
    //        answerId = ques.answerId,
    //        content = ques.content,
    //        isCorect = ques.isCorect
    //    };
    //    return doQuestion;
    //}

    public static BO.Question ConverBlToDal(this DO.Question ques)
    {
        if (ques is null) return null!;
        BO.Question boQuestion = new BO.Question();
        boQuestion.questionId = ques.questionId;
        boQuestion.content = ques.content;
        boQuestion.testId = ques.testId;
        return boQuestion;
    }

    public static DO.Question ConverDalToBl(this BO.Question ques)
    {
        if (ques is null) return null!;
        DO.Question doQuestion = new DO.Question
        {
            questionId = ques.questionId,
            questionType = (DO.questionType)ques.questionType,
            content = ques.content,
           isCorect= ques.isCorect,
        };
        return doQuestion;
    }
}
