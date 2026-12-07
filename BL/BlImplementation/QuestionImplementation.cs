using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlImplementation;

internal class QuestionIm_lementation : IQuestion
{
    private DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(Question item)
    {
        if
        DO.Question question = item.ToDO();
        try
        {
            // Add the question to the data source and get the generated ID
            int questionId = _dal.question.Create(question);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("Failed to create question.", ex);
        }
    }
    /*
     הוספת שאלה חדשה.
בדיקות תקינות: נבדוק שקיימת תשובה נכונה אחת בלבד.
נוסיף תחילה את השאלה עצמה, כאשר השדה של תשובה נכונה עדיין ריק. נשמור את המזהה שנוצר.
אח"כ נוסיף בלולאה את כל התשובות עם מזהה השאלה שנשמרה, נשמור את המזהה שנוצר עבור התשובה המסומנת כתשובה נכונה.
נשמור באובייקט השאלה את המזהה שנוצר ואת המזהה של התשובה הנכונה.
נבצע עדכון לשאלה.
נחזיר את מזהה השאלה כערך מוחזר.
*/
    public void Delete(int id)
    {
        throw new NotImplementedException();
    }

    public Question? Read(int id)
    {
        throw new NotImplementedException();
    }

    public Question? Read(Func<Question, bool> filter)
    {
        throw new NotImplementedException();
    }

    public List<Question?> ReadAll(Func<Question, bool>? filter = null)
    {
        throw new NotImplementedException();
    }

    public void Update(Question item)
    {
        throw new NotImplementedException();
    }
}
