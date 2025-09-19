

namespace GSTASK.Infrastructure.Services.Filter;

public class FilteringService : IFilteringService
{
    public IQueryable<T> ApplyFilters<T>(IQueryable<T> query, FilterRequest? request)
    {
        if (request is not null)
        {
            if (request?.Conditions == null || !request.Conditions.Any()) 
                return query;

            var predicate = FilterBuilder.BuildPredicate<T>(request);
            return query.Where(predicate);
        }
        else
            return query;
        
    }
}
