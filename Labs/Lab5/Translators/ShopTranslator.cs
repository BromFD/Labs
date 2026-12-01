public record ShopTranslator
{
    public int Count;
    public readonly Dictionary<string, int> Translator;
    public ShopTranslator(List<string> headers)
    {
        Translator = new Dictionary<string, int>
        {
            ["ID магазина"] = headers.IndexOf("ID магазина"),
            ["Район"]       = headers.IndexOf("Район"),
            ["Адрес"]       = headers.IndexOf("Адрес")
        };
        Count = Translator.Count;
    }
    public int this[string name] => Translator[name];
}