## API Controllers
You are a C# developer that specializes in ASP.NET Core.

Make sure to read and ingest the general instructions file (.github/copilot-instructions.md) 
and the C# instructions (.github/instructions/csharp.instructions.md).  

All updates in this lab take place in the AutoLot.Api Project.  

# Create the BaseCrudController
Class Name: BaseCrudController
Location: Controllers/Base  
Inherits: BaseAppController  
Is Generic: Yes  
- Generic Type Parameter: TEntity  
- Generic Constraint(s): BaseEntity, new()  
Is Abstract: Yes  
Class Attributes: None

Constructor:  
  - Primary constructor with parameters: IAppLogger appLogger, IBaseRepo<TEntity> baseRepo
  
Protected Class Level Variables:  
- MainRepoInstance (readonly, type: IBaseRepo<TEntity>, set from constructor)

Protected Methods:  
-   protected virtual void ValidateEntity(TEntity entity)  
-   protected virtual bool HandleWriteException (CustomDbUpdateException exception)  => false;

Public Methods:  
- GetAll (HttpGet)   
  - Returns: ActionResult<List<TEntity>>  
  - Implementation: calls MainRepoInstance.GetAllAsList() and returns Ok() with the result)  
- GetOne (HttpGet("{id}"))  
  - Returns: ActionResult<TEntity>  
  - Implementation: calls MainRepoInstance.GetOne(id) and returns Ok() with the result, or NotFound() if null)  
- UpdateOne (HttpPut("{id}"))  
  - Returns: ActionResult<TEntity>   
  - Implementation: If route id does not match entity id (entity.Id), returns BadRequest.  Call ValidateEntry. Then If model state is invalid, returns ValidationProblem(ModelState).  
    If model state is invalid, returns ValidationProblem(ModelState).     
    Otherwise, calls MainRepoInstance.Update(entity) and returns Ok() with the result. Wrap in a try catch block to catch a CustomDbUpdateException. In the handler, If HandleWriteException returns true, returns ValidationProblem(ModelState) otherwide throw.  
- AddOne (HttpPost)  
  - Returns: ActionResult<TEntity>  
  - Implementation: If model state is valid, call ValidateEntry. Then If model state is invalid, returns ValidationProblem(ModelState).  
    Otherwise, calls MainRepoInstance.Add(entity) and returns CreatedAtAction(nameof(GetOne), new { id = entity.Id }, entity). Wrap in a try catch block to catch a CustomDbUpdateException. In the handler, If HandleWriteException returns true, returns ValidationProblem(ModelState) otherwide throw. 
- DeleteOne (HttpDelete("{id}"))  
  - Returns: ActionResult  
  - Implementation: If route id does not match entity id (entity.Id), returns BadRequest.     
    Otherwise, calls MainRepoInstance.Delete(id) and returns NoContent().


# Create the BaseCrudController
Class Name: CarCrudController
Location: Controllers/Base  
Inherits: BaseCrudController<Car>  
Is Generic: No  
Is Abstract: Yes  
Class Attributes: None

```csharp
namespace AutoLot.Api.Controllers.Base;

public abstract class CarCrudController(IAppLogger appLogger, ICarRepo carRepo, IMakeRepo makeRepo)
    : BaseCrudController<Car>(appLogger, carRepo)
{
    private const string MakeError = "The selected make is no longer available. Choose another make or reload the page.";

    protected override void ValidateEntity(Car entity)
    {
        if (makeRepo.FindAsNoTracking(entity.MakeId) is null)
        {
            ModelState.AddModelError(nameof(Car.MakeId), MakeError);
        }
    }

    protected override bool HandleWriteException(CustomDbUpdateException exception)
    {
        if (exception.InnerException is not DbUpdateException { InnerException: SqlException sqlException } ||
            !sqlException.Errors.Cast<SqlError>().Any(error => error.Number == 547 &&
                error.Message.Contains("\"FK_Inventory_Makes_MakeId\"", StringComparison.Ordinal)))
        {
            return false;
        }

        AppLoggerInstance.LogAppWarning("The selected make was deleted before the vehicle could be saved.");
        ModelState.AddModelError(nameof(Car.MakeId), MakeError);
        return true;
    }
}
```
# Update the GlobalUsings.cs file
Add the following global using to the GlobalUsings.cs file:
```csharp
global using AutoLot.Api.Controllers.Base;
```

# Create the CarsController
Class Name: CarsController
Location: Controllers/AutoLot  
Inherits: BaseCrudController<Car>  
Is Generic: No  
Class Attributes: None (inherited from BaseCrudController)
Constructor:  
  - Primary constructor with parameters: IAppLogger appLogger, ICarRepo carRepo

Public Methods:  
- ByMake (HttpGet("bymake/{makeId?}"))   
  - Returns: ActionResult<List<Car>>  
  - Implementation: if makeId is provided and > 0, calls carRepo.GetAllByAsList(makeId) and returns Ok() with the result;   
    otherwise, calls MainRepoInstance.GetAllAsList() and returns Ok() with the result)  

# Create the CarDriversController
Class Name: CarDriversController
Location: Controllers/AutoLot  
Inherits: BaseCrudController<CarDriver>  
Is Generic: No  
Class Attributes: None (inherited from BaseCrudController)
Constructor:  
  - Primary constructor with parameters: IAppLogger appLogger, ICarDriverRepo carDriverRepo  

# Create the DriversController
Class Name: DriversController
Location: Controllers/AutoLot    
Inherits: BaseCrudController<Driver>  
Is Generic: No  
Class Attributes: None (inherited from BaseCrudController)
Constructor:  
  - Primary constructor with parameters: IAppLogger appLogger, IDriverRepo driverRepo  
    
# Create the MakesController
Class Name: MakesController
Location: Controllers/AutoLot    
Inherits: BaseCrudController<Make>  
Is Generic: No  
Class Attributes: None (inherited from BaseCrudController)
Constructor:  
  - Primary constructor with parameters: IAppLogger appLogger, IMakeRepo makeRepo  
  
# Create the RadiosController
Class Name: RadiosController
Location: Controllers/AutoLot  
Inherits: BaseCrudController<Radio>  
Is Generic: No  
Class Attributes: None (inherited from BaseCrudController)
Constructor:  
  - Primary constructor with parameters: IAppLogger appLogger, IRadioRepo radioRepo  
    
