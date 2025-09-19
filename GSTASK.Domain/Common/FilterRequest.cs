
namespace GSTASK.Domain.Common;

public class FilterRequest
{
    public FilterLogic Logic { get; set; } = FilterLogic.And;
    public List<FilterCondition> Conditions { get; set; } = new();
}
