public record Shipping
{
    public string? Id {get; set;}
    public string? Date {get; set;}
    public string? ShopId {get; set;}
    public string? SKU {get; set;}
    public string? OperationType {get; set;}
    public string? Amount {get; set;}

    public Shipping(List<string> values, ShippingTranslator trans)
    {
        Id = values[trans["ID операции"]] ?? null;
        Date = values[trans["Дата"]] ?? null;
        ShopId = values[trans["ID магазина"]] ?? null;
        SKU = values[trans["Артикул"]] ?? null;
        OperationType = values[trans["Тип операции"]] ?? null;
        Amount = values[trans["Количество упаковок, шт"]] ?? null;
    }

    public List<string> ToRow(ShippingTranslator t)
    {
        var row = new string[t.Count];

        row[t["ID операции"]] = Id ?? "";
        row[t["Дата"]] = Date ?? "";
        row[t["ID магазина"]] = ShopId ?? "";
        row[t["Артикул"]] = SKU ?? "";
        row[t["Тип операции"]] = OperationType ?? "";
        row[t["Количество упаковок, шт"]] = Amount ?? "";

        return row.ToList();
    }
}