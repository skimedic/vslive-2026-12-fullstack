// Copyright Information
// ==================================
// AutoLot - AutoLot.Api - BaseCrudController.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/28
// ==================================

namespace AutoLot.Api.Controllers.Base;

public abstract class BaseCrudController<TEntity>(IAppLogger appLogger, IBaseRepo<TEntity> baseRepo) : BaseAppController(appLogger) where TEntity : BaseEntity, new()
{
    protected readonly IBaseRepo<TEntity> MainRepoInstance = baseRepo;

    protected virtual void ValidateEntity(TEntity entity) { }
    protected virtual bool HandleWriteException(CustomDbUpdateException exception) => false;
    [HttpGet]
    public ActionResult<List<TEntity>> GetAll() => Ok(MainRepoInstance.GetAllAsList());

    [HttpGet("{id}")]
    public ActionResult<TEntity> GetOne(int id)
    {
        var entity = MainRepoInstance.Find(id);
        return entity == null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    public ActionResult<TEntity> AddOne(TEntity entity)
    {
        if (ModelState.IsValid)
        {
            ValidateEntity(entity);
        }
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }
        try
        {
            MainRepoInstance.Add(entity);
        }
        catch (CustomDbUpdateException ex)
        {
            if (!HandleWriteException(ex))
            {
                throw;
            }
            return ValidationProblem(ModelState);
        }
        return CreatedAtAction(nameof(GetOne), new { id = entity.Id }, entity);
    }

    [HttpPut("{id}")]
    public ActionResult<TEntity> UpdateOne(int id, TEntity entity)
    {
        if (id != entity.Id)
        {
            return BadRequest();
        }

        if (ModelState.IsValid)
        {
            ValidateEntity(entity);
        }
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        try
        {
            MainRepoInstance.Update(entity);
        }
        catch (CustomDbUpdateException ex)
        {
            if (!HandleWriteException(ex))
            {
                throw;
            }
            return ValidationProblem(ModelState);
        }
        return Ok(entity);
    }

    [HttpDelete("{id}")]
    public ActionResult DeleteOne(int id, TEntity entity)
    {
        if (id != entity.Id)
        {
            return BadRequest();
        }

        MainRepoInstance.Delete(entity);
        return NoContent();
    }
}