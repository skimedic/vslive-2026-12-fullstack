## Data Services Part (Shared)
You are a C# developer that specializes in ASP.NET Core and Entity Framework Core.

Make sure to read and ingest the general instructions file (.github/copilot-instructions.md) and the C# instructions (.github/instructions/csharp.instructions.md).

All updates in this lab take place in the AutoLot.Services Project.
# Update the project file
Add the following to the AutoLot.Services.csproj file (if it doesn't already exist):
```xml
  <PropertyGroup>
    <Features>runtime-async=on</Features>
  </PropertyGroup>
```

# Create directories
Add the following directories to the AutoLot.Services project:

DataServices  
DataServices/Dal  
DataServices/Interfaces  
DataServices/Interfaces/Base  
DataServices/Dal/Base  

# Update the GlobalUsings.cs file
Add the following global usings to the GlobalUsings.cs file:
```csharp
global using AutoLot.Dal.Repos.Interfaces;
global using AutoLot.Dal.Repos.Interfaces.Base;
global using AutoLot.Models.Entities;
global using AutoLot.Models.Entities.Base;
global using AutoLot.Services.DataServices.Interfaces;
global using AutoLot.Services.DataServices.Interfaces.Base;
global using AutoLot.Services.DataServices.Dal.Base;
```

## Interface Name: IDataServiceBase  
Location: DataServices/Interfaces/Base  
Is Generic: Yes  
- Generic Type Parameter: TEntity  
- Generic Constraint(s): BaseEntity, new()  
  
Methods:  
- GetAllAsync (parameters: none, returns Task<IList<TEntity>>)
- FindAsync (parameters: int id, returns Task<TEntity>)
- UpdateAsync (parameters: TEntity entity, bool persist = true, returns Task<TEntity>)
- DeleteAsync (parameters: TEntity entity, bool persist = true, returns Task)
- AddAsync (parameters: TEntity entity, bool persist = true, returns Task<TEntity>)

## Interface Name: ICarDataService  
Location: DataServices/Interfaces  
Implements: IDataServiceBase<Car>
Is Generic: No  
  
Methods:  
- GetAllByMakeIdAsync (parameters: int? makeId, returns Task<IList<Car>>)

## Interface Name: IMakeDataService  
Location: DataServices/Interfaces  
Implements: IDataServiceBase<Make>
Is Generic: No  
  
## Class Name: DalDataServiceBase
Location: DataServices/Dal/Base  
Implements: IDataServiceBase<TEntity>  
Is Generic: Yes  
- Generic Type Parameter: TEntity  
- Generic Constraint(s): BaseEntity, new()  
Is Abstract: Yes  

Constructor:  
  - Primary constructor with parameters: IAppLogger appLoggerInstance, IBaseRepo<TEntity> baseRepoInstance
  
Protected Class Level Variables:  
- AppLoggerInstance (readonly, type: IAppLogger, set from constructor)
- BaseRepoInstance (readonly, type: IBaseRepo<TEntity>, set from constructor)
  
Public Methods:  
Implement all methods from the interface by calling into the relevant BaseRepoInstance method. The return values should all be wrapped in Task.FromResult so the methods themselves do not need to be async. The persist parameter should be passed to the BaseRepoInstance method.
  
## Class Name: CarDalDataService
Location: DataServices/Dal
Derives from: DalDataServiceBase<Car>
Implements: ICarDataService
  
Constructor:  
- Primary constructor with parameters: IAppLogger appLogger, ICarRepo carRepo  
  
Implement the GetAllByMakeIdAsync method with the following:  
```csharp
 => Task.FromResult(makeId.HasValue
            ? carRepo.GetAllByAsList(makeId.Value)
            : carRepo.GetAllIgnoreQueryFiltersAsList());
```

## Class Name: MakeDalDataService
Location: DataServices/Dal
Derives from: DalDataServiceBase<Make>
Implements: IMakeDataService
  
Constructor:  
- Primary constructor with parameters: IAppLogger appLogger, IMakeRepo makeRepo  
  
