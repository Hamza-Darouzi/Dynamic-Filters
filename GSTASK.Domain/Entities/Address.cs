


using Newtonsoft.Json;

namespace GSTASK.Domain.Entities;

public class LanguagePropertyModel : Dictionary<string, string>
{
    public void Create(string lang, string content)
    {
        if (lang != "en" && lang != "ar")
            throw new Exception($"Your Language {lang} doesn't appear in database");

        Add(lang, content);
    }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}