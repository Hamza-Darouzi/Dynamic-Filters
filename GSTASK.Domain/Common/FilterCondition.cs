
namespace GSTASK.Domain.Common;

public class FilterCondition
{
    public string ColumnName { get; set; }
    public FilterOperator Operator { get; set; }
    public string Value { get; set; } // We'll parse this based on property type
}