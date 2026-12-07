using DO;
using DalApi;
using Dal;
using System.Reflection;
using Tools;

namespace Dal;

internal class StudentsImplementation : IStudents
{
    public int Create(Students student)
    {
        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "Create",
            $"Start: studentId={student.studentId} - studentCode={student.studentCode}"
        );

        var exists = DataSource.students.Any(s => s?.studentCode == student.studentCode);
        if (exists)
        {
            Tools.LogManager.Log(
                MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
                MethodBase.GetCurrentMethod()?.Name ?? "Create",
                $"Error: studentId={student.studentCode} already exists"
            );
            throw new DalAlreadyExistsException();
        }
        var newStudent = student with { studentCode = GetStudentCode(student) };
        DataSource.students.Add(newStudent);

        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "Create",
            $"End: created studentId={student.studentId} - studentCode={student.studentCode}"
        );

        return newStudent.studentCode;
    }

    public Students? Read(int studentCode)
    {
        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "Read",
            $"Start: studentCode={studentCode}"
        );

        var student = DataSource.students.FirstOrDefault(s => s?.studentCode == studentCode);

        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "Read",
            $"End: read executed for studentCode={studentCode}"
        );

        return student;
    }
    public Students? Read(Func<Students, bool> filter)
    {
        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "Read",
            "Start"
        );

        if (filter == null)
            throw new ArgumentNullException(nameof(filter));

        var result = DataSource.students.FirstOrDefault(qe => qe != null && filter(qe));

        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "Read",
            "End"
        );

        return result;
    }
    public List<Students> ReadAll(Func<Students, bool>? filter = null)
    {
        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "ReadAll",
            "Start"
        );

        var result = filter == null
            ? DataSource.students.ToList()
            : DataSource.students.Where(filter).ToList();

        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "ReadAll",
            "End"
        );

        return result;
    }

    public void Update(Students student)
    {
        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "Update",
            $"Start: studentId={student.studentId} - studentCode={student.studentCode}"
        );

        var updatedStudent = DataSource.students.FirstOrDefault(s => s?.studentCode == student.studentCode);
        if (updatedStudent != null)
        {
            DataSource.students.Remove(updatedStudent);
            DataSource.students.Add(student);

            Tools.LogManager.Log(
                MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
                MethodBase.GetCurrentMethod()?.Name ?? "Update",
                $"End: successfully updated studentId={student.studentId} - studentCode={student.studentCode}"
            );
        }
        else
        {
            Tools.LogManager.Log(
                MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
                MethodBase.GetCurrentMethod()?.Name ?? "Update",
                $"Error: studentId={student.studentCode} does not exist"
            );
            throw new DalDoesNotExistException();
        }
    }

    public void Delete(int studentCode)
    {
        Tools.LogManager.Log(
            MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
            MethodBase.GetCurrentMethod()?.Name ?? "Delete",
            $"Start: studentCode={studentCode}"
        );

        var student = DataSource.students.FirstOrDefault(s => s?.studentCode == studentCode);
        if (student != null)
        {
            DataSource.students.Remove(student);
            Tools.LogManager.Log(
                MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
                MethodBase.GetCurrentMethod()?.Name ?? "Delete",
                $"End: successfully deleted studentCode={studentCode}"
            );
        }
        else
        {
            Tools.LogManager.Log(
                MethodBase.GetCurrentMethod()?.DeclaringType?.FullName ?? "DalList",
                MethodBase.GetCurrentMethod()?.Name ?? "Delete",
                $"Error: studentCode={studentCode} does not exist"
            );
            throw new DalDoesNotExistException();
        }
    }

    public int GetStudentCode(Students student)
    {
        return student.studentId+student.testId;
    }
}