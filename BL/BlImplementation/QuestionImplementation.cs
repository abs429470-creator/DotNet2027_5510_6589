using BlApi;
using BO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlImplementation;

internal class QuestionImplementation : IQuestion
{
    private DalApi.IDal _dal = DalApi.Factory.Get;

    public int Create(Question item)
    {
        
          
        DO.Question question = item.ToDO();
        try
        {
            if (item is null)
                throw new BlAurgumentNullExeption("Cannot create null Question.");
            if (item.answers is not null && item.answers.Count(a => a.answerId == item.isCorect) != 1)
                throw new BlInvalidValueException("Question must have exactly one correct answer.");
            if (string.IsNullOrWhiteSpace(item.content))
                throw new BlMissingValueException("Question content cannot be null or empty.");

            DO.Question doQ = item.ToDO();
            int newQId = _dal.question.Create(doQ);
            int correctId = 0;
            bool hasCorrectAnswer = false;
            foreach (BO.Answer boAns in item.answers)
            {
                int ansId = _dal.answer.Create(boAns.ToDO());
                if (boAns.correctAnswer)
                {
                    correctId = ansId;
                    hasCorrectAnswer = true;
                }
            }
            if (!hasCorrectAnswer) throw new BlInvalidValueException("Question must have exactly one correct answer.");
            _dal.question.Update(_dal.question.Read(newQId) with { isCorect = correctId });
            return newQId;
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BlException($"Failed to create question.", ex);
        }
        catch (Exception ex)
        {
            throw new BlException($"An unexpected error occurred while creating question.", ex);
        }
        
    }
   
    public void Delete(int id)
    {
        try
        {
            try
            {
               _dal.answer.ReadAll(a => a.questionId == id).ToList().ForEach(a => _dal.answer.Delete(a.answerId));
            }
            catch (Dal.DalExceptions ex)
            {
                throw new BlDoesNotExistException($"Failed to delete an answer of question with id {id}.", ex);
            }
            _dal.question.Delete(id);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BlDoesNotExistException($"Doesn't exist question with id {id}.", ex);
        }
        catch (Exception ex)
        {
            throw new BlException($"Failed to delete question with id {id}.", ex);
        }
    }

    public Question? Read(int id)
    {
        try
        {
            DO.Question? doQ = _dal.question.Read(id);
            if (doQ is null) throw new BO.BlDoesNotExistException($"Question with id {id} does not exist.");
            return RetrievingQuestion(doQ);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Question with id {id} does not exist.", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlDoesNotExistException($"Failed to read question with id {id}.", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException($"An unexpected error occurred while reading question with id {id}.", ex);
        }
    }

    public Question? Read(Func<Question, bool> filter)
    {
        try
        {
            DO.Question? doQ = _dal.question.Read(filter:q => filter(RetrievingQuestion(q)));
            if (doQ is null) throw new BO.BlDoesNotExistException($"Question with the specified filter does not exist.");
            return RetrievingQuestion(doQ);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Failed to read question with the specified filter.", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Failed to read question with the specified filter.", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException($"An unexpected error occurred while reading question with the specified filter.", ex);
        }
    }

    public List<Question?> ReadAll(Func<Question, bool>? filter = null)
    {
        try
        {
            var doQuestions = _dal.question.ReadAll();
            var questions = doQuestions.Select(q => RetrievingQuestion(q)).ToList();
            if (filter is null)throw new BO.BlException($"Filter cannot be null.");
            questions = questions.Where(filter).ToList();
            return questions!;
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Failed to read all questions.", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException($"An unexpected error occurred while reading all questions.", ex);
        }
    }

    public void Update(Question item)
    {
        try
        {
            if (item.answers?.Count(a => a.correctAnswer) != 1)
                throw new BO.BlInvalidInputException("Question must have exactly one correct answer.");

            _dal.question.Update(item.ToDO());
            foreach (BO.Answer a in item.answers)
                _dal.answer.Update(a.ToDO());

        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Question with id {item.questionId} does not exist.", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Failed to update question with id {item.questionId}.", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException($"An unexpected error occurred while updating question with id {item.questionId}.", ex);
        }
    }
    public BO.Question RetrievingQuestion(DO.Question retrievingQuestion) 
    {
        BO.Question question = new BO.Question
        {
            questionId = retrievingQuestion.questionId,
            content = retrievingQuestion.content,
            questionType = (BO.questionType)retrievingQuestion.questionType,
            isCorect = retrievingQuestion.isCorect
        };
        question.answers = _dal.answer.ReadAll(a => a.questionId == retrievingQuestion.questionId)
                                     .Select(a => new BO.Answer
                                     {
                                         answerId = a.answerId,
                                         questionId = a.questionId,
                                         content = a.content,
                                         correctAnswer = a.answerId == retrievingQuestion.isCorect
                                     }).ToList();
        return question;
    }
}
