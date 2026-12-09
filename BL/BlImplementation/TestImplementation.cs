using BlApi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlImplementation;

internal class TestImplementation:ITest
{
    private DalApi.IDal _dal = DalApi.Factory.Get;
    public int Create(BO.Test test)
    {
        if (test is null) throw new BO.BlAurgumentNullExeption("Test is null");
        try
        {
            int code = _dal.test.Create(BO.Tool.ToDO(test));
            _dal.test.Update(BO.Tool.ToDO(test) with { testId = code });
            return code;
        }
        catch (Dal.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException($"Test {test.testId} already exists", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error creating test {test.testId}", ex);
        }
    }

    public void Update(BO.Test test)
    {
        if (test is null) throw new BO.BlAurgumentNullExeption("Test is null");
        try
        {
            _dal.test.Update(BO.Tool.ToDO(test));
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Test {test.testId} does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error updating test {test.testId}", ex);
        }
    }

    public void Delete(int id)
    {
        try
        {
            _dal.test.Delete(id);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Test {id} does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error deleting test {id}", ex);
        }
    }

    public BO.Test? Read(int id)
    {
        try
        {
            DO.Test? doTest = _dal.test.Read(id);
            return doTest is null ? null : BO.Tool.ToBO(doTest);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException($"Test {id} does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException($"Error reading test {id}", ex);
        }
    }

    public BO.Test? Read(Func<BO.Test, bool> filter)
    {
        if (filter is null) throw new BO.BlAurgumentNullExeption("Filter is null");
        try
        {
            DO.Test? doTest = _dal.test.Read(t => filter(BO.Tool.ToBO(t)));
            return doTest is null ? null : BO.Tool.ToBO(doTest);
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Test does not exist", ex);
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException("Error reading test by filter", ex);
        }
    }

    public List<BO.Test?> ReadAll(Func<BO.Test, bool>? filter = null)
    {
        try
        {
            // מתודות הרחבה בשירשור
            return _dal.test.ReadAll(null)
                .Where(t => t is not null)
                .Select(t => BO.Tool.ToBO(t!))
                .Where(b => filter is null || filter(b!))
                .ToList();
        }
        catch (Dal.DalExceptions ex)
        {
            throw new BO.BlException("Error reading tests", ex);
        }
    }
}
