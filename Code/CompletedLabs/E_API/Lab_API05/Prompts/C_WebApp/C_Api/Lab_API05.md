## API Controller and Model Documentation
You are a C# developer specializing in ASP.NET Core.

Before making changes, read and follow:
- `.github/copilot-instructions.md`
- `.github/instructions/csharp.instructions.md`

## Scope and constraints
- Only modify code in `AutoLot.Api` and `AutoLot.Models` as described below.
- Do not change behavior unrelated to this task.
- Do not duplicate attributes or XML comments that already exist.
- Preserve existing formatting/style conventions in each file.

# AutoLot.Api Project Updates
Apply the following updates in the `AutoLot.Api` project.

## 1) Update controller action methods with `Produces` metadata
For the BaseAppController, add the following attributes unless an equivalent variant already exists:
```csharp
[ProducesResponseType<ValidationProblemDetails>(
    StatusCodes.Status400BadRequest,
    "application/problem+json")]  
[ProducesResponseType<ProblemDetails>(
    StatusCodes.Status500InternalServerError,
    "application/problem+json")]  
```

For all controller methods that return JSON, add the following:
```csharp
[Produces("application/json")]
```
   
For the all Controller action methods, add the success status attribute that matches the method response:
- OK responses:
```csharp
[ProducesResponseType<[type of action result unless it's generic]>(StatusCodes.Status200OK)]
```
- Created/CreatedAt responses:
```csharp
[ProducesResponseType<[type of action result unless it's generic]>(StatusCodes.Status201Created)]
```
- NoContent responses:
```csharp
[ProducesResponseType(StatusCodes.Status204NoContent)]
```
- NoContent responses:
```csharp
[ProducesResponseType(StatusCodes.Status404NotFound)]
```

## 3) Update controller action methods with endpoint metadata
Add both attributes to all controller action methods, using endpoint-specific text:
```csharp
[EndpointSummary("Summary of the endpoint")]
[EndpointDescription("Longer description of the endpoint, followed by an example, and the JSON request body if applicable")]
```

## 4) Update action method parameters with descriptions
Add a `Description` attribute to all action method parameters, using parameter-specific text:
```csharp
[Description("Description of the parameter")]
```

# AutoLot.Models Project Updates
Apply the following updates in the `AutoLot.Models` project.

## 5) Add XML documentation to model classes and properties
For entity classes `BaseEntity`, `Car`, `CarDriver`, `Driver`, `Make`, `Model`, and `Radio`:
- Add `///` XML documentation to the class and all public properties.
- Each property must include both `<summary>` and `<remarks>`.
- Place the XML comments before any existing attributes on the property.

## Completion criteria
- All required metadata and comments are present.
- No duplicate equivalent attributes/comments were introduced.
- Project builds successfully after changes.
