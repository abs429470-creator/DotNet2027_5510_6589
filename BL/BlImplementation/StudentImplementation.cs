namespace BlImplementation;

internal class StudentImplementation : BlApi.IStudent
{
    private readonly DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(BO.Student student)
    {
        if (student is null) throw new BO.BlAurgumentNullExeption("Student is null");
        try
        {
            int code = _dal.student.Create(BO.Tool.ToDO(student));
            _dal.student.Update(BO.Tool.ToDO(student) with { studentCode = code });
            return code;
        }
        catch (Dal.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Student {student.studentId} already exists", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error creating student {student.studentId}", ex);
        }
    }

    public void Update(BO.Student student)
    {
        if (student is null) throw new BO.BlAurgumentNullExeption("Student is null");
        try
        {
            _dal.student.Update(BO.Tool.ToDO(student));
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Student {student.studentId} does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error updating student {student.studentId}", ex);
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
            throw new BO.BlDoesNotExistException($"Student {id} does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error deleting student {id}", ex);
        }
    }

    public BO.Student? Read(int id)
    {
        try
        {
            DO.Students? doStudent = _dal.student
                .ReadAll(s => s!.studentId == id)
                .FirstOrDefault();

            return doStudent is null ? null : BO.Tool.ToBO(doStudent);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Student {id} does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error reading student {id}", ex);
        }
    }

    public BO.Student? Read(Func<BO.Student, bool> filter)
    {
        if (filter is null) throw new BO.BlAurgumentNullExeption("Filter is null");
        try
        {
            DO.Students? doStudent = _dal.student.Read(s => filter(BO.Tool.ToBO(s)));
            return doStudent is null ? null : BO.Tool.ToBO(doStudent);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Student does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException("Error reading student by filter", ex);
        }
    }

    public List<BO.Student?> ReadAll(Func<BO.Student, bool>? filter = null)
    {
        try
        {
            // מתודות הרחבה בשירשור
            return _dal.student.ReadAll(null)
                .Where(s => s is not null)
                .Select(s => (BO.Student?)BO.Tool.ToBO(s!))
                .Where(b => filter is null || filter(b!))
                .ToList();
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException("Error reading students", ex);
        }
    }

    public List<BO.Test> GetTestsForStudent(int studentId)
    {
        try
        {
            var query =
                from doStudent in _dal.student.ReadAll(s =>
                    s!.studentId == studentId && s.mark < 70)
                join doTest in _dal.test.ReadAll(t =>
                    t!.dateOfTest >= DateTime.Now)
                on doStudent!.testId equals doTest!.testId
                select BO.Tool.ToBO(doTest);

            return query.ToList();
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Failed to get tests for student {studentId}", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error getting tests for student {studentId}", ex);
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

            // מתודות הרחבה בשירשור — שאלות לפי סוג המבחן, בסדר אקראי, עד count
            return _dal.question.ReadAll(q => (int)q!.questionType == (int)doTest.testType)
                .Where(q => q is not null)
                .OrderBy(_ => Guid.NewGuid())
                .Take(doTest.count)
                .Select(q => BO.Tool.ToBO(q!,
                    _dal.answer.ReadAll(a => a!.questionId == q!.questionId)!
                        .Where(a => a is not null)
                        .Cast<DO.Answer>()))
                .ToList();
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error starting test for student {student.studentId}", ex);
        }
    }

    public void CheckTest(BO.Student student)
    {
        if (student is null) throw new BO.BlAurgumentNullExeption("Student is null");
        try
        {
            if (student.questionExaminees is null || student.questionExaminees.Count == 0)
                throw new BO.BlInvalidValueException("No answers were submitted");

            // כל השאלות — להשוואת answerId של הנבחן ל-isCorect
            List<DO.Question> questions = _dal.question.ReadAll(null)!
                .Where(q => q is not null)
                .Cast<DO.Question>()
                .ToList();
         
            // ספירת תשובות נכונות: isCorect מכיל את ה-answerId של התשובה הנכונה
            int correctCount = student.questionExaminees
                .Count(qe =>
                {
                    DO.Question? question = questions.FirstOrDefault(q => q.questionId == qe.questionId);
                    return question is not null && qe.examineeAnswerId == question.isCorect;
                });

            int mark = (int)Math.Round(100.0 * correctCount / student.questionExaminees.Count);

            // מחיקת תשובות קודמות של אותו תלמיד באותו מבחן
            List<DO.QuestionExaminee> existing = _dal.questionExaminee
                .ReadAll(qe => qe!.studentId == student.studentId && qe.testId == student.testId)!
                .Where(qe => qe is not null)
                .Cast<DO.QuestionExaminee>()
                .ToList();

            existing.ForEach(qe => _dal.questionExaminee.Delete(qe.questionExamineeId));

            // שמירת התשובות הנוכחיות
            student.questionExaminees
                .Select(qe => BO.Tool.ToDO(qe, student.studentId, student.testId))
                .ToList()
                .ForEach(doQe => _dal.questionExaminee.Create(doQe));

            // עדכון הציון ב-Students
            int studentCode = student.studentId + student.testId;
            DO.Students? doStudent = _dal.student.Read(studentCode);
            if (doStudent is not null)
                _dal.student.Update(doStudent with { mark = mark });
        }
        catch (BO.BlException) { throw; }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException(
                $"Student {student.studentId} or test {student.testId} does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error checking test for student {student.studentId}", ex);

        }
    }
}
