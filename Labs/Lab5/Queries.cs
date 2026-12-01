using System.Globalization;
using System.Text.Json.Serialization;
using Labs;
using Labs.Lab2;
 
class Queries
{
    private Database _database;
 
    public Queries(Database database)
    {
        _database = database;
    }
 
    // На какую сумму товара типа X поступило в магазины района Y
    public int Query1(string productName, string district)
    {
        List<Shop> shops = _database.Shops;
        List<Shipping> shippings = _database.Shippings;
        List<Product> products = _database.Products;
 
        int total = (
            from ship in shippings
            join shop in shops on ship.ShopId equals shop.Id
            join p in products on ship.SKU equals p.SKU
            where p.Name == productName
            && shop.District == district
            && ship.OperationType == "Поступление"
            select (int.TryParse(p.Price, out var resultP) ? resultP : 0)
            * (int.TryParse(ship.Amount, out var resultA) ? resultA : 0)
        ).Sum();
 
        return total;
    }
 
    // Id и названия товаров типа X проданных в магазинах на улице Y за определённый промежуток времени
    public List<(string, string)> Query2(string productType, string street, DateTime since, DateTime to)
    {
        List<Shop> shops = _database.Shops;
        List<Shipping> shippings = _database.Shippings;
        List<Product> products = _database.Products;
 
        var disstiled = (
            from ship in shippings
            join shop in shops on ship.ShopId equals shop.Id
            join p in products on ship.SKU equals p.SKU
            let date = DateTime.TryParseExact(ship.Date,
            "M/d/yy", CultureInfo.InvariantCulture,
            DateTimeStyles.None, out DateTime result) ? result : default
            where p.Department == productType
            && ship.OperationType == "Продажа"
            && (shop.Address?.Contains(street) ?? false)
            && date >= since && date <= to
            select (Id: p.SKU, Name: p.Name)
        ).Distinct().ToList();
 
        return disstiled;
    }
 
    // Товары отсортированные по количеству проданных упаковок (id, название)
    public List<(string, string)> Query3()
    {
        List<Shipping> shippings = _database.Shippings;
        List<Product> products = _database.Products;
 
        var sorted = (
            from ship in shippings
            join p in products on ship.SKU equals p.SKU
            where ship.OperationType == "Продажа"
            group ship by new { ship.SKU, p.Name } into g
            let results = (Id: g.Key.SKU,
            Name: g.Key.Name, Amount:
            g.Sum(x => int.TryParse(x.Amount, out var a) ? a : 0))
            orderby results.Amount descending
            select (Id: results.Id, results.Name)
        ).ToList();
 
        return sorted;
    }
 
    // Количество товаров типа X
    public int Query4(string productType)
    {
        List<Product> products = _database.Products;
 
        int count = (
            from p in products
            where p.Department == productType
            select p
        ).Count();
 
        return count;
    }
}
 