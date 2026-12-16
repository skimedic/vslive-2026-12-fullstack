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
  
Public Methods:  
- GetAll (HttpGet)   
  - Returns: ActionResult<List<TEntity>>  
  - Implementation: calls MainRepoInstance.GetAllAsList() and returns Ok() with the result)  
- GetOne (HttpGet("{id}"))  
  - Returns: ActionResult<TEntity>  
  - Implementation: calls MainRepoInstance.GetOne(id) and returns Ok() with the result, or NotFound() if null)  
- UpdateOne (HttpPut("{id}"))  
  - Returns: ActionResult<TEntity>   
  - Implementation: If route id does not match entity id (entity.Id), returns BadRequest.     
    If model state is invalid, returns ValidationProblem(ModelState).     
    Otherwise, calls MainRepoInstance.Update(entity) and returns Ok() with the result  
- AddOne (HttpPost)  
  - Returns: ActionResult<TEntity>  
  - Implementation: If model state is invalid, returns ValidationProblem(ModelState).  
    Otherwise, calls MainRepoInstance.Add(entity) and returns CreatedAtAction(nameof(GetOne), new { id = entity.Id }, entity).  
- DeleteOne (HttpDelete("{id}"))  
  - Returns: ActionResult  
  - Implementation: If route id does not match entity id (entity.Id), returns BadRequest.     
    Otherwise, calls MainRepoInstance.Delete(id) and returns NoContent().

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
    
