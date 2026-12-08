

namespace BlImplementation;

internal class StudentImplementation : BlApi.IStudent
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(BO.Student student)
    {
        try
        {
            return _dal.student.Create(BO.Tool.ToDO(student));
        }
        catch (Dal.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException("Student already exists", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error creating student", ex);
        }
    }

    public void Update(BO.Student student)
    {
        try
        {
            _dal.student.Update(BO.Tool.ToDO(student));
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Student does not exist", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error updating student", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            _dal.student.Delete(id);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Student does not exist", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error deleting student", ex);
        }
    }

    public BO.Student Read(int id)
    {
        try
        {
            return BO.Tool.ToBO(_dal.student.Read(id));
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Student does not exist", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error reading student", ex);
        }
    }

    public List<BO.Student> ReadAll(Func<BO.Student, bool>? filter = null)
    {
        try
        {
            return _dal.student.ReadAll(
                filter == null ? null :
                (Func<DO.Students, bool>)(s => filter(BO.Tool.ToBO(s)))
            ).Select(s => BO.Tool.ToBO(s)).ToList();
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error reading students", ex);
        }
    }

    public BO.Student Read(Func<BO.Student, bool> filter)
    {
        try
        {
            return BO.Tool.ToBO(
                _dal.student.Read(
                    (Func<DO.Students, bool>)(s => filter(BO.Tool.ToBO(s)))
                )
            );
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Student does not exist", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error reading student", ex);
        }
    }
    public List<BO.Test> GetTestsForStudent(int studentId)
    {
        try
        {
            var query = from doStudent in _dal.student.ReadAll(null)
                        where doStudent!.studentId == studentId
                        join doTest in _dal.test.ReadAll(null) on doStudent.testId equals doTest!.testId
                        select BO.Tool.ToBO(doTest);

            return query.ToList();
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlDoesNotExistException($"Failed to get tests for student {studentId}", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException($"Failed to get tests for student {studentId}", ex);
        }
    }

    public List<BO.Question> StartTest(BO.Student student)
    {
        if (student is null) throw new BO.BlAurgumentNullExeption("Student is null");
        try
        {
            DO.Test? doTest = _dal.test.Read(student.testId);
            if (doTest is null)
                throw new BO.BlDoesNotExistException($"Test {student.testId} does not exist");

            List<DO.Answer> allAnswers = _dal.answer.ReadAll(null)!;

            // מתודות הרחבה
            return _dal.question.ReadAll(q => (int)q!.questionType == (int)doTest.testType)
        .Select(q => BO.Tool.ToBO(q!, allAnswers!))
        .Take(doTest.count)
        .ToList();
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Failed to start test for student {student.studentId}", ex);
        }
    }

    public void CheckTest(BO.Student student)
    {
        if (student is null) throw new BO.BlAurgumentNullExeption("Student is null");
        try
        {
            if (student.questionExaminees is null || student.questionExaminees.Count == 0)
                throw new BO.BlInvalidValueException("No answers were submitted");

            List<DO.Question> questions = _dal.question.ReadAll(null)!;

            int correctCount = student.questionExaminees.Count(qe =>
            {
                DO.Question? question = questions.FirstOrDefault(q => q.questionId == qe.questionId);
                return question is not null && qe.examineeAnswerId == question.isCorect;
            });

            int mark = (int)Math.Round(100.0 * correctCount / student.questionExaminees.Count);

            DO.Students? doStudent = _dal.student.Read(student.studentId);
            if (doStudent is not null)
                _dal.student.Update(doStudent with { mark = mark });
            student.questionExaminees
                .Select(qe => BO.Tool.ToDO(qe, student.studentId, student.testId))
                .ToList()
                .ForEach(doQe => _dal.questionExaminee.Create(doQe));
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Failed to check test for student {student.studentId}", ex);
        }
    }
}