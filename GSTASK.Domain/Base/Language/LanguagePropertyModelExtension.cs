

using Newtonsoft.Json;

namespace GSTASK.Domain.Base.Language;

public static class LanguagePropertyModelExtension
{
    public static PropertyBuilder<LanguagePropertyModel> JsonConverter(this PropertyBuilder<LanguagePropertyModel> propertybuilder)
    {
        var comparer = new ValueComparer<LanguagePropertyModel>(
            (l1, l2) => JsonConvert.SerializeObject(l1) == JsonConvert.SerializeObject(l2),
            v => v == null ? 0 : JsonConvert.SerializeObject(v).GetHashCode(),
            v => JsonConvert.DeserializeObject<LanguagePropertyModel>(JsonConvert.SerializeObject(v)));

        propertybuilder
            .HasConversion(
                v => JsonConvert.SerializeObject(v),
                v => JsonConvert.DeserializeObject<LanguagePropertyModel>(v) ?? new LanguagePropertyModel(),
                comparer)
            .HasColumnType("NVARCHAR(MAX)");

        return propertybuilder;
    }

    [DbFunction("SearchLanguageProperty", "dbo")]
    public static bool SearchLanguageProperty(string jsonColumn, string searchTerm)
    {
        // This method body won't be executed client-side, so can throw or return false
        return false;
    }

    public static string ToLanguage(this long languageId) => languageId switch
    {
        1 => "ar",
        2 => "en",
        3 => "fr"
    };
}