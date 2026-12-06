
namespace BlApi;

    public interface IStudent:ICrud<BO.Student>
    {
    List<BO.Test> GetTestsForStudent(int studentId);

    List<BO.Question> StartTest(BO.Student student);

    void CheckTest(BO.Student student);
}

