## Moving to DataServices
You are a C# developer that specializes in ASP.NET Core and Entity Framework Core.

Make sure to read and ingest the general instructions file (.github/copilot-instructions.md) and the C# instructions (.github/instructions/csharp.instructions.md).

All updates in this lab take place in the AutoLot.Mvc Project.

# Update the project file
Add the following to the AutoLot.Mvc.csproj file:
```xml
  <PropertyGroup>
    <Features>runtime-async=on</Features>
  </PropertyGroup>
```
# Update the GlobalUsings.cs file
Add the following global usings to the GlobalUsings.cs file:
```csharp
global using AutoLot.Services.DataServices.Dal;
global using AutoLot.Services.DataServices.Interfaces;
global using AutoLot.Services.DataServices.Interfaces.Base;
```
# Update the DI Container
Add the following to the DI Container in Program.cs:
```csharp
builder.Services.AddScoped<ICarDataService, CarDalDataService>();
builder.Services.AddScoped<IMakeDataService, MakeDalDataService>();
```

# Update the BaseCrudController
Replace the IBaseRepo<TEntity> constructor parameters with the following:
```csharp
IDataServiceBase<TEntity> baseDataService
```
Update the protected class variable BaseDataServiceInstance type and name to readonly IDataServiceBase<TEntity> BaseDataServiceInstance and assign the value from the constructor parameter.  

Update GetLookupValues to return Task<SelectList> and update the implementation to 
```csharp
=> Task.FromResult<SelectList>(null); 
```
Add the Async suffix to the method name.
  
Update GetOneEntity to be async, return Task<TEntity> call the MainDataServiceBase method, and add the Async suffix to the method name.  

Update all public Action methods to be async, return Task<IActionResult>, and call the corresponding async methods on the data service or in the controller. Add the Async suffix to the method names. For the RedirectToAction calls, use the nameof operator to reference the method names, but remove the Async suffix in the call. For example:
```csharp
return RedirectToAction(nameof(IndexAsync).RemoveAsyncSuffix());
```
The Create and Edit action methods need to capture the returned entity from the data service and pass it to the View method. For example:
```csharp
    var savedEntity = await BaseDataServiceInstance.AddAsync(entity);
    return RedirectToAction(nameof(DetailsAsync)
        .RemoveAsyncSuffix(), new
    {
        id = savedEntity.Id
    });
```

  
# Update the CarsController
Update the CarsController to inherit from BaseCrudController<Car> and update the constructor by replacing ICarRepo and IMakeRepo with ICarDataService and IMakeDataService parameters. Call the base constructor with the ICarDataService parameter. Update all calls to _carRepo to use carDataService instead.
  
# Update the HomeController
Update the HomeController RazorSyntax Action method to be async, return Task<IActionResult>, take an ICarDataService parameter instead of ICarRepo, and add the Async suffix to the method name. Update the call to use the corresponding async method on the data service instead of the repo method. Do not make any other methods async.
  
# Update the MakesController
Update the MakesController to inherit from BaseCrudController<Make> and update the constructor by replacing IMakeRepo with IMakeDataService parameter. Call the base constructor with the IMakeDataService parameter. Update the Index method to be async, return Task<IActionResult>, and add the Async suffix to the method name. Update the call to use IndexAsync instead of Index.  
  
## Update the MenuViewComponent
Update the MakeViewComponent to take an IMakeDataService parameter instead of IMakeRepo. Update the Invoke method to be async, return Task<IViewComponentResult>, and add the Async suffix to the method name. Update the call to use the corresponding async method on the data service instead of the repo method.

## Update the TagHelpers
Update each of the tag helpers to set the actionname of the form to the corresponding async method name. For example, in the MakeTagHelper, set the actionname to "IndexAsync" instead of "Index". Remove the Async suffix using the extension method. For example:
```csharp
ActionName = nameof(CarsController.IndexAsync).RemoveAsyncSuffix();
```
