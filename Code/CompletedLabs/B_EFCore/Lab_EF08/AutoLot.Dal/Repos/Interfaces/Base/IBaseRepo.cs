// Copyright Information
// ==================================
// AutoLot - AutoLot.Dal - IBaseRepo.cs
// All samples copyright Philip Japikse
// http://www.skimedic.com 2026/11/25
// ==================================

namespace AutoLot.Dal.Repos.Interfaces.Base;

public interface IBaseRepo<T> : IBaseViewRepo<T> where T : BaseEntity, new()
{
    T Find(int? id);
    T FindAsNoTracking(int id);
    T FindIgnoreQueryFilters(int id);
    /// <summary>Finds an untracked entity with all query filters ignored.</summary>
    T FindIgnoreQueryFiltersAsNoTracking(int id);
    void ExecuteParameterizedQuery(string sql, object[] sqlParametersObjects);
    int Add(T entity, bool persist = true);
    int AddRange(IList<T> entities, bool persist = true);
    int Update(T entity, bool persist = true);
    int UpdateRange(IList<T> entities, bool persist = true);
    int Delete(int id, long timeStamp, bool persist = true);
    int Delete(T entity, bool persist = true);
    int DeleteRange(IList<T> entities, bool persist = true);
    int ExecuteBulkUpdate(Expression<Func<T, bool>> whereClause, Action<UpdateSettersBuilder<T>> setPropertyCalls);
    int ExecuteBulkDelete(Expression<Func<T, bool>> whereClause);
    int SaveChanges();
    IQueryable<T> GetAllHistory();

    IQueryable<T> GetHistoryAsOf(DateTime dateTime);

    IQueryable<T> GetHistoryBetween(DateTime startDateTime, DateTime endDateTime);

    IQueryable<T> GetHistoryContainedIn(DateTime startDateTime, DateTime endDateTime);

    IQueryable<T> GetHistoryFromTo(DateTime startDateTime, DateTime endDateTime);
}