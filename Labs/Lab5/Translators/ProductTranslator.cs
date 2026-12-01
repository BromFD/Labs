public record ProductTranslator
{
    public int Count;
    public readonly Dictionary<string, int> Translator;
    public ProductTranslator(List<string> headers)
    {
        Translator = new Dictionary<string, int>
        {
            ["Артикул"]               = headers.IndexOf("Артикул"),
            ["Отдел"]                 = headers.IndexOf("Отдел"),
            ["Наименование товара"]   = headers.IndexOf("Наименование товара"),
            ["Ед_изм"]                = headers.IndexOf("Ед_изм"),
            ["Количество в упаковке"] = headers.IndexOf("Количество в упаковке"),
            ["Цена за упаковку"]      = headers.IndexOf("Цена за упаковку"),
        };
        Count = Translator.Count;
    }
    public int this[string name] => Translator[name];
}