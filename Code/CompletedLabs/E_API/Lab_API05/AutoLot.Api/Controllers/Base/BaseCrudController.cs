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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("List all resources")]
    [EndpointDescription("Returns all resources of this type. Example: GET /api/{controller}.")]
    public ActionResult<List<TEntity>> GetAll() => Ok(MainRepoInstance.GetAllAsList());

    [HttpGet("{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [EndpointSummary("Get a resource by identifier")]
    [EndpointDescription("Returns the resource with the specified identifier, or a not-found response when it does not exist. Example: GET /api/{controller}/1.")]
    public ActionResult<TEntity> GetOne([Description("The identifier of the resource to retrieve.")] int id)
    {
        var entity = MainRepoInstance.Find(id);
        return entity == null ? NotFound() : Ok(entity);
    }

    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [EndpointSummary("Create a resource")]
    [EndpointDescription("Creates a resource and returns its location and representation. Example: POST /api/{controller} with a JSON object matching the resource schema, such as {\"color\":\"Blue\",\"petName\":\"Roadster\",\"makeId\":1} for a car.")]
    public ActionResult<TEntity> AddOne([Description("The resource data to create, supplied as a JSON request body.")] TEntity entity)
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
    [ProducesResponseType(StatusCodes.Status200OK)]
    [EndpointSummary("Update a resource")]
    [EndpointDescription("Updates the resource with the specified identifier and returns the updated representation. Example: PUT /api/cars/1 with JSON body {\"id\":1,\"color\":\"Blue\",\"petName\":\"Roadster\",\"makeId\":1}.")]
    public ActionResult<TEntity> UpdateOne([Description("The identifier of the resource to update.")] int id, [Description("The updated resource data, supplied as a JSON request body.")] TEntity entity)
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
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [EndpointSummary("Delete a resource")]
    [EndpointDescription("Deletes the resource with the specified identifier. Example: DELETE /api/cars/1 with the matching resource representation in the JSON request body.")]
    public ActionResult DeleteOne([Description("The identifier of the resource to delete.")] int id, [Description("The resource data to delete, supplied as a JSON request body.")] TEntity entity)
    {
        if (id != entity.Id)
        {
            return BadRequest();
        }

        MainRepoInstance.Delete(entity);
        return NoContent();
    }
}