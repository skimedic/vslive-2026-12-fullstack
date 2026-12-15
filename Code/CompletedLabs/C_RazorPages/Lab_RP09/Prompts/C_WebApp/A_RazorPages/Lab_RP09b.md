## Moving to DataServices
You are a C# developer that specializes in ASP.NET Core and Entity Framework Core.

Make sure to read and ingest the general instructions file (.github/copilot-instructions.md) and the C# instructions (.github/instructions/csharp.instructions.md).  

All updates in this lab take place in the AutoLot.Web Project.

# Update the project file
Add the following to the AutoLot.Web.csproj file:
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

# Update the BasePageModel
Replace the IBaseRepo<TEntity> constructor parameters with the following:
```csharp
IDataServiceBase<TEntity> baseDataService
```
Update the protected class variable BaseDataServiceInstance type and name to readonly IDataServiceBase<TEntity> BaseDataServiceInstance and assign the value from the constructor parameter.  

Update GetLookupValues to return Task and update the implementation to 
```csharp
{
    LookupValues = null;
    return Task.CompletedTask;
}
```
Add the Async suffix to the method name.
  
Update GetOneEntity to be async, return Task call the MainDataServiceBase method, and add the Async suffix to the method name.  

Update all public methods to be async, return Task<IActionResult>, and call the corresponding async methods on the data service or in the controller. Add the Async suffix to the method names. For the RedirectToPage calls, use the nameof operator to reference the method names, but remove the Async suffix in the call. For example:
```csharp
return RedirectToPage(nameof(IndexAsync).RemoveAsyncSuffix());
```
The Create and Edit action methods need to capture the returned entity from the data service and pass it to the View method. For example:
```csharp
    var savedEntity = await BaseDataServiceInstance.AddAsync(entity);
    return RedirectToPage(nameof(DetailsAsync)
        .RemoveAsyncSuffix(), new
    {
        id = savedEntity.Id
    });
```

  
# Update the Cars Pages
Update the all code behind classes in the Pages/Cars folder in the following manner:
Update the constructor by replacing ICarRepo and IMakeRepo with ICarDataService and IMakeDataService parameters. Call the base constructor with the ICarDataService parameter. Update all Page Handlers that call into any of the data services to the async equivalent and call the corresponding async methods on the data service. Example:
```csharp
public async Task OnGetAsync()
    {
        await GetLookupValuesAsync();
        Entity = new Car();
    }
```

Pages that implement GetLookupValues must be converted to the async equivalent and should call the corresponding async method on the data service. For example:
```csharp
    protected override async Task GetLookupValuesAsync() =>
        LookupValues =
            new SelectList((await makeDataService.GetAllAsync()).OrderBy(m => m.Name), nameof(Make.Id),
                nameof(Make.Name));
```

# Update the Makes Pages
Update the all code behind classes in the Areas/Admin/Pages/Makes folder in the following manner:
Update the constructor by replacing IMakeRepo with IMakeDataService parameters. Call the base constructor with the IMakeDataService parameter. Update all Page Handlers that call into any of the data services to the async equivalent and call the corresponding async methods on the data service. Example:
```csharp
public async Task OnGetAsync()
    {
        await GetLookupValuesAsync();
        Entity = new Car();
    }
```
## Update the MenuViewComponent
Update the MakeViewComponent to take an IMakeDataService parameter instead of IMakeRepo. Update the Invoke method to be async, return Task<IViewComponentResult>, and add the Async suffix to the method name. Update the call to use the corresponding async method on the data service instead of the repo method.

## Update the RazorSyntax PageModel
Update the code behind class for the Pages/RazorSyntax page in the following manner:
Update the constructor by replacing ICarRepo and IMakeRepo with ICarDataService and IMakeDataService parameters. Update the OnGet method to use the Async version, and call the appropriate methods on the data services. 

