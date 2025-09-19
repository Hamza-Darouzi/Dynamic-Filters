

namespace GSTASK.Infrastructure.Services.Filter;
public interface IFilteringService
{
    IQueryable<T> ApplyFilters<T>(IQueryable<T> query, FilterRequest? request);
}
