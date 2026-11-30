using DO;
using DalApi;


namespace Dal;
internal sealed class  DalList : IDal
{
    private static readonly DalList instance=new DalList();
    public static DalList Instance  { get{ return instance; } }
    private DalList()
    {

    }
    public IStudents student => new StudentsImplementation();
    public IAnswer answer => new AnswersImplementation();
    public IQuestionExaminee questionExaminee => new QuestionExamineeImplementation();
    public ITest test => new TestImplementation();
    public IQuestion question => new QuestionImplementation();

  
}
