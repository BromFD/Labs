public record Product
{
    public string? SKU {get; set;}
    public string? Department {get; set;}
    public string? Name {get; set;}
    public string? Unit {get; set;}
    public string? Amount {get; set;}
    public string? Price {get; set;}

    public Product(List<string> values, ProductTranslator trans)
    {
        SKU = values[trans["Артикул"]] ?? null;
        Department = values[trans["Отдел"]] ?? null;
        Name = values[trans["Наименование товара"]] ?? null;
        Unit = values[trans["Ед_изм"]] ?? null;
        Amount = values[trans["Количество в упаковке"]] ?? null;
        Price = values[trans["Цена за упаковку"]] ?? null;
    }
    public List<string> ToRow(ProductTranslator t)
    {
        var row = new string[t.Count];

        row[t["Артикул"]] = SKU ?? "";
        row[t["Отдел"]] = Department ?? "";
        row[t["Наименование товара"]] = Name ?? "";
        row[t["Ед_изм"]] = Unit ?? "";
        row[t["Количество в упаковке"]] = Amount ?? "";
        row[t["Цена за упаковку"]] = Price ?? "";

        return row.ToList();
    }
}