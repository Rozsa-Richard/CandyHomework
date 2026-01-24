using gyak;
using gyak.Services;

var fileService = new FileService();
var candyService = new CandyService();
var saleService = new SaleService();
var statService = new StatService();

//var candies = fileService.ReadCandyFile();
//var sales = fileService.ReadSaleFile();

var root = fileService.ReadJsonFile();

var candies = root.candies;
var sales = root.sales;


Console.WriteLine("Fájlok sikeresen beolvasva!");

while (true)
{
    Menu operation;
    bool quit = false;
    Console.Write($"Mit szeretne csinálni (Cukorkák listázása-1, Cukor hozzáadás-2, Cukor frissítése-3, Cukor törlése-4, Eladások listázása-5, Eladás hozzáadása-6, Eladás frissítése-7, Eladás törlése-8, Statisztika-9 Kilépés-0): ");
    var operationStr = Console.ReadLine();
    var check = Enum.TryParse(operationStr, out operation);
    if (check)
    {
        switch (operation)
        {
            case Menu.ListCandies:
                candyService.ListCandies(candies);
                break;
            case Menu.AddCandy:
                var candy = candyService.AddCandy(candies);
                candies.Add(candy);
                break;
            case Menu.UpdateCandy:
                candies = candyService.UpdateCandy(candies);
                break;
            case Menu.DeleteCandy:
                candies = candyService.DeleteCandy(candies);
                break;
            case Menu.ListSales:
                saleService.ListSales(sales, candies);
                break;
            case Menu.AddSale:
                var sale = saleService.AddSale(sales, candies);
                if (sale != null)
                {
                    var candyUpdate = candies.SingleOrDefault(x => x.Id == sale.CandyId);
                    candies.Remove(candyUpdate);
                    candyUpdate.Stock = candyUpdate.Stock - sale.Quantity;
                    candies.Add(candyUpdate);
                    candies = candies.OrderBy(x => x.Id).ToList();
                    sales.Add(sale);
                }
                else
                    Console.WriteLine("Nincs ennyi a raktárban.");
                break;
            case Menu.UpdateSale:
                var newSales = saleService.UpdateSale(sales, candies);
                if (newSales == null)
                    Console.WriteLine("Nincs ennyi a raktárban.");
                else
                {
                    sales = newSales;
                }
                break;
            case Menu.DeleteSale:
                sales = saleService.DeleteSale(sales);
                break;
            case Menu.QuitAndSave:
                quit = true;
                break;
            case Menu.Statistic:
                statService.MostSoldCandy(sales, candies);
                statService.NotSoldCandies(sales, candies);
                statService.AllIncome(sales);
                break;
            default:
                Console.WriteLine("Nincs ilyen lehetőség, próbáld újra!");
                break;
        }
    }
    else Console.WriteLine("Nincs ilyen lehetőség, próbáld újra!");
    if (quit) break;
}

//fileService.WriteCandyFile(candies);
//fileService.WriteSaleFile(sales);

fileService.WriteJsonFile(candies, sales);

Console.WriteLine("Sikeresen mentve, viszlát!");

