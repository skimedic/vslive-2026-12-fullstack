## Temporal Table Updates
You are a C# developer that specializes in Entity Framework Core.

Make sure to read and ingest the general instructions file (.github/copilot-instructions.md) and the C# instructions (.github/instructions/csharp.instructions.md).
All updates in this lab take place in the AutoLot.Dal and AutoLot.Models Projects.

# AutoLot.Models Project Updates
## Update the Configuration Files
The configuration files for each stored entity (in the AutoLot.Models.Entities namespace) need to be updated to add the temporal table configuration. The configuration files are located in the Entities/Configuration folder. Add the following code to each configuration file, using the following pattern:
```csharp
    builder.ToTable( tb => tb.IsTemporal(ttb =>
    {
      ttb.HasPeriodEnd("ValidTo");
      ttb.HasPeriodStart("ValidFrom");
      ttb.UseHistoryTable("InventoryAudit", "dbo");
    }));
```
Use the following History table names for each entity:  
| Entity    | History Table Name      |
| --------- | ----------------------- |
| Car       | InventoryAudit          |
| CarDriver | InventoryToDriversAudit |
| Driver    | DriversAudit            |
| Make      | MakesAudit              |
| Radio     | RadiosAudit             |  

## Create the Temporal View Model Class

### Class Name: TemporalViewModel  
Location: AutoLot.Models/ViewModels  
Is Generic: Yes  
- Generic Type Parameter: TEntity  
- Generic Constraint(s): BaseEntity, new()  
  
Public Properties:  
- Entity (public, TEntity)
- ValidFrom (DateTime)
- ValidTo (DateTime)

# AutoLot.Dal Project Updates
## Create the Temporal repositories

## Interface Name: ITemporalTableBaseRepo
Location: AutoLot.Dal/Repos/Interfaces/Base
Derives from: IBaseRepo
Is Generic: Yes  
- Generic Type Parameter: TEntity  
- Generic Constraint(s): BaseEntity, new()  
  
Methods:  
- GetAllHistory  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: none  

- GetHistoryAsOf  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: DateTime dateTime  

- GetHistoryBetween  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: DateTime startDateTime, DateTime endDateTime  

- GetHistoryContainedIn  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: DateTime startDateTime, DateTime endDateTime  

- GetHistoryFromTo
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: DateTime startDateTime, DateTime endDateTime  

## Class Name: TemporalTableBaseRepo
Location: AutoLot.Dal/Repos/Base
Derives from: BaseRepo<TEntity>
Implements: ITemporalTableBaseRepo
Is Generic: Yes  
- Generic Type Parameter: TEntity  
- Generic Constraint(s): BaseEntity, new()  
  
Constructors:  
  - Protected constructor with parameters: ApplicationDbContext context
  - Protected constructor with parameters: DbContextOptions<ApplicationDbContext> options
  
Internal Methods:  
- ConvertToUtc  
  - Return Type: DateTime  
  - Parameters: DateTime dateTime  
  - Method Expression Body:  
  ```csharp
  => TimeZoneInfo.ConvertTimeToUtc(dateTime, TimeZoneInfo.Local);
  ```
- ExecuteQuery  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: IQueryable<TEntity> query  
  - Method Expression Body:  
  ```csharp
  => query.OrderBy(e => EF.Property<DateTime>(e, "ValidFrom")).Select(e => new TemporalViewModel<TEntity>
  {
      Entity = e,
      ValidFrom = EF.Property<DateTime>(e, "ValidFrom"),
      ValidTo = EF.Property<DateTime>(e, "ValidTo")
  });
  ```
- GetAllHistory  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: none  
  - Method Expression Body:  
  ```csharp
  => ExecuteQuery(Context.Set<TEntity>().TemporalAll());
  ```

- GetHistoryAsOf  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: DateTime dateTime  
  - Method Expression Body:  
  ```csharp
  => ExecuteQuery(Table.TemporalAsOf(ConvertToUtc(dateTime)));
  ```

- GetHistoryBetween  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: DateTime startDateTime, DateTime endDateTime  
  - Method Expression Body:  
  ```csharp
  => ExecuteQuery(Table.TemporalBetween(ConvertToUtc(startDateTime), ConvertToUtc(endDateTime)));
  ```

- GetHistoryContainedIn  
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: DateTime startDateTime, DateTime endDateTime  
  - Method Expression Body:  
  ```csharp
  => ExecuteQuery(Table.TemporalContainedIn(ConvertToUtc(startDateTime), ConvertToUtc(endDateTime)));
  ```

- GetHistoryFromTo
  - Return Type: IQueryable<TemporalViewModel<TEntity>>  
  - Parameters: DateTime startDateTime, DateTime endDateTime  
  - Method Expression Body:  
  ```csharp
  => ExecuteQuery(Table.TemporalFromTo(ConvertToUtc(startDateTime), ConvertToUtc(endDateTime)));
  ```

## Update the Entity Interfaces 
- Update all of the repo interfaces to derive from ITemporalTableBaseRepo<[NameOfEntity]> instead of IBaseRepo<[NameOfEntity]>.  

## Update the Entity Repos 
- Update all of the repos in the AutoLot.Dal/Repos folder to derive from the TemporalTableBaseRepo<[NameOfEntity]> class.


