public record Shop
{
    public string? Id {get; set;}
    public string? District {get; set;}
    public string? Address {get; set;}

    public Shop(List<string> values, ShopTranslator trans)
    {
        Id = values[trans["ID магазина"]] ?? null;
        District = values[trans["Район"]] ?? null;
        Address = values[trans["Адрес"]] ?? null;
    }
    public List<string> ToRow(ShopTranslator t)
    {
        var row = new string[t.Count];
        row[t["ID магазина"]] = Id ?? "";
        row[t["Район"]]       = District ?? "";
        row[t["Адрес"]]       = Address ?? "";
        return row.ToList();
    }
}