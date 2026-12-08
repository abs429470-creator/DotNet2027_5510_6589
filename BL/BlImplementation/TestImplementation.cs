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
        try
        {
            return _dal.test.Create(BO.Tool.ToDO(test));
        }
        catch (Dal.DalAlreadyExistsException ex)
        {
            throw new BO.BlAlreadyExistsException("Test already exists", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error creating test", ex);
        }
    }

    public void Update(BO.Test test)
    {
        try
        {
            _dal.test.Update(BO.Tool.ToDO(test));
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Test does not exist", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error updating test", ex);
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
            throw new BO.BlDoesNotExistException("Test does not exist", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error deleting test", ex);
        }
    }

    public BO.Test Read(int id)
    {
        try
        {
            return BO.Tool.ToBO(_dal.test.Read(id));
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Test does not exist", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error reading test", ex);
        }
    }

    public List<BO.Test> ReadAll(Func<BO.Test, bool>? filter = null)
    {
        try
        {
            return _dal.test.ReadAll(
                filter == null ? null :
                (Func<DO.Test, bool>)(t => filter(BO.Tool.ToBO(t)))
            ).Select(s => BO.Tool.ToBO(s)).ToList();
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error reading tests", ex);
        }
    }

    public BO.Test Read(Func<BO.Test, bool> filter)
    {
        try
        {
            return BO.Tool.ToBO(
                _dal.test.Read(
                    (Func<DO.Test, bool>)(t => filter(BO.Tool.ToBO(t)))
                )
            );
        }
        catch (Dal.DalDoesNotExistException ex)
        {
            throw new BO.BlDoesNotExistException("Test does not exist", ex);
        }
        catch (Exception ex)
        {
            throw new BO.BlException("Error reading test", ex);
        }
    }
}
