using System.Collections;
 
public class Database
{
    private ExcelManager _manager;
    public Dictionary<string, Func<IList>> s2t;
    private readonly Dictionary<string, Func<string, bool>> delete;
    private readonly Dictionary<string, Func<List<string>, bool>> add;
    public List<Shop> Shops { get; private set; } = new();
    public List<Shipping> Shippings { get; private set; } = new();
    public List<Product> Products { get; private set; } = new();
 
    public Database(string path)
    {
        _manager = new ExcelManager(path);
        s2t = new Dictionary<string, Func<IList>>
        {
            ["магазин"]          = () => Shops,
            ["движение товаров"] = () => Shippings,
            ["товар"]            = () => Products,
        };
        delete = new Dictionary<string, Func<string, bool>>
        (StringComparer.OrdinalIgnoreCase)
        {
            ["магазин"]          = key => 
            Shops.RemoveAll(s => s.Id == key) > 0,
            ["движение товаров"] = key => 
            Shippings.RemoveAll(s => s.Id == key) > 0,
            ["товар"]            = key => 
            Products.RemoveAll(p => p.SKU == key) > 0,
        };
        add = new Dictionary<string, Func<List<string>, bool>>
        (StringComparer.OrdinalIgnoreCase)
        {
            ["магазин"] = row =>
            {
                var shop = new Shop(row,
                    new ShopTranslator(_manager.Headers2String("Магазин")));
                return AddUnique(Shops, shop, s => s.Id == shop.Id);
            },
            ["движение товаров"] = row =>
            {
                var ship = new Shipping(
                    row, new ShippingTranslator(
                        _manager.Headers2String("Движение товаров")));
                return AddUnique(Shippings, ship, s => s.Id == ship.Id);
            },
            ["товар"] = row =>
            {
                var prod = new Product(
                    row, new ProductTranslator(
                        _manager.Headers2String("Товар")));
                return AddUnique(Products, prod, p => p.SKU == prod.SKU);
            },
        };
    }
 
    public void Load()
    {
        var shopT = new ShopTranslator(
            _manager.Headers2String("Магазин"));
        var shipT = new ShippingTranslator(
            _manager.Headers2String("Движение товаров"));
        var prodT = new ProductTranslator(
            _manager.Headers2String("Товар"));
 
        Shops = _manager.Rows2List("Магазин")
        .Select(r => new Shop(r, shopT)).ToList();
        Shippings = _manager.Rows2List("Движение товаров")
        .Select(r => new Shipping(r, shipT)).ToList();
        Products = _manager.Rows2List("Товар")
        .Select(r => new Product(r, prodT)).ToList();
    }
 
    public bool Delete(string key, string sheet)
    {
        if (!delete.TryGetValue(sheet.Trim(), out var erased))
        {
            throw new ArgumentException($"Таблицы \"{sheet}\" нет в базе.");
        }
        return erased(key.Trim());
    }
 
    private static bool AddUnique<T>(List<T> list, T item, Func<T, bool> sameKey)
    {
        if (list.Any(sameKey))
        {
            return false;
        }
        list.Add(item);
        return true;
    }
 
    public bool Add(string sheet, List<string> row)
    {
        if (!add.TryGetValue(sheet.Trim(), out var append))
        {
            throw new ArgumentException($"Таблицы \"{sheet}\" нет в базе.");
        }
        return append(row);
    }
 
    public List<string> Headers(string sheet)
    {
        return _manager.Headers2String(sheet);
    }
 
    public void Save()
    {
        var shopHeaders = _manager.Headers2String("Магазин");
        var shipHeaders = _manager.Headers2String("Движение товаров");
        var prodHeaders = _manager.Headers2String("Товар");
 
        var shopT = new ShopTranslator(shopHeaders);
        var shipT = new ShippingTranslator(shipHeaders);
        var prodT = new ProductTranslator(prodHeaders);
 
        _manager.WriteRows("Магазин", Shops.Select(s => s.ToRow(shopT)).ToList());
        _manager.WriteRows("Движение товаров", Shippings.Select(s => s.ToRow(shipT)).ToList());
        _manager.WriteRows("Товар", Products.Select(s => s.ToRow(prodT)).ToList());
    }
}
 