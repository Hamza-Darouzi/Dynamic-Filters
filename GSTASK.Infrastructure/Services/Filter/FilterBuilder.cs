
namespace GSTASK.Infrastructure.Services.Filter;

public static class FilterBuilder
{
    public static Expression<Func<T, bool>> BuildPredicate<T>(FilterRequest request)
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        Expression finalExpression = null;

        foreach (var filter in request.Conditions)
        {
            var property = Expression.Property(parameter, filter.ColumnName);
            var propertyType = property.Type;

         
            Expression comparison;
            if (propertyType == typeof(LanguagePropertyModel))
            {
                var searchMethod = typeof(LanguagePropertyModelExtension).GetMethod("SearchLanguageProperty", new[] { typeof(string), typeof(string) });
                var jsonProperty = Expression.Property(parameter, filter.ColumnName); 

                //var toStringMethod = typeof(object).GetMethod("ToString");
                //var jsonStringExpression = Expression.Call(jsonProperty, toStringMethod);

                var searchTermConstant = Expression.Constant(filter.Value);
                //comparison = Expression.Call(searchMethod, jsonStringExpression, searchTermConstant);
                comparison = Expression.Call(searchMethod, jsonProperty, searchTermConstant);
            }
            else
            {
                object typedValue = Convert.ChangeType(filter.Value, Nullable.GetUnderlyingType(propertyType) ?? propertyType);
                var constant = Expression.Constant(typedValue, propertyType);
                comparison = filter.Operator switch
                {
                    FilterOperator.Equal => Expression.Equal(property, constant),
                    FilterOperator.NotEqual => Expression.NotEqual(property, constant),
                    FilterOperator.LessThan => Expression.LessThan(property, constant),
                    FilterOperator.LessThanOrEqual => Expression.LessThanOrEqual(property, constant),
                    FilterOperator.GreaterThan => Expression.GreaterThan(property, constant),
                    FilterOperator.GreaterThanOrEqual => Expression.GreaterThanOrEqual(property, constant),
                    FilterOperator.Contains => propertyType == typeof(string) ? Expression.Call(property, typeof(string).GetMethod("Contains", new[] { typeof(string) }), constant)
                                                                              : throw new NotSupportedException($"Contains operator is only supported for string and LanguagePropertyModel types"),
                    _ => throw new NotSupportedException($"Operator {filter.Operator} is not supported")
                };
            }

            finalExpression = finalExpression == null
                ? comparison
                : request.Logic == FilterLogic.And
                    ? Expression.AndAlso(finalExpression, comparison)
                    : Expression.OrElse(finalExpression, comparison);
        }

        return finalExpression != null
            ? Expression.Lambda<Func<T, bool>>(finalExpression, parameter)
            : x => true; // No filters, return all
    }
}
