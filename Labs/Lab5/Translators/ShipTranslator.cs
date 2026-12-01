public record ShippingTranslator
{
    public int Count;
    public readonly Dictionary<string, int> Translator;
    public ShippingTranslator(List<string> headers)
    {
        Translator = new Dictionary<string, int>
        {
            ["ID операции"]             = headers.IndexOf("ID операции"),
            ["Дата"]                    = headers.IndexOf("Дата"),
            ["ID магазина"]             = headers.IndexOf("ID магазина"),
            ["Артикул"]                 = headers.IndexOf("Артикул"),
            ["Количество упаковок, шт"] = headers.IndexOf("Количество упаковок, шт"),
            ["Тип операции"]            = headers.IndexOf("Тип операции"),
        };
        Count = Translator.Count;
    }
    public int this[string name] => Translator[name];
}