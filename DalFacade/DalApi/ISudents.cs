using DO;
namespace DalApi;
//Interface for defining CRUD operations for Students entity
public interface IStudents : ICrud<Students>
{
    public int GetStudentCode(Students student);
}
