using gyak.Models;
using System.Text.Json;
namespace gyak.Services
{
    public class FileService
    {
        public List<Candy> ReadCandyFile()
        {
            var candyRows = File.ReadLines("candy.csv");
            var candys = new List<Candy>();

            foreach (var row in candyRows.Skip(1))
            {
                var data = row.Split(',');
                candys.Add(new Candy
                {
                    Id = int.Parse(data[0]),
                    Name = data[1],
                    Price = int.Parse(data[2]),
                    Stock = int.Parse(data[3]),
                });
            }
            return candys;
        }
        public List<Sale> ReadSaleFile()
        {
            var saleRows = File.ReadLines("sale.csv");
            var sales = new List<Sale>();

            foreach (var row in saleRows.Skip(1))
            {
                var data = row.Split(",");
                sales.Add(new Sale
                {
                    Id = int.Parse(data[0]),
                    CandyId = int.Parse(data[1]),
                    Quantity = int.Parse(data[2]),
                    Sum = int.Parse(data[3]),
                });
            }
            return sales;
        }
        public void WriteCandyFile(List<Candy> candies)
        {
            var rows = new List<string>();
            rows.Add("Id,Name,Price,Stock");
            foreach (var item in candies)
                rows.Add($"{item.Id},{item.Name},{item.Price},{item.Stock}");
            File.WriteAllLines("candy.csv",rows);
        }
        public void WriteSaleFile(List<Sale> sales) 
        {
            var rows = new List<string>();
            rows.Add("Id,CandyId,Quantity,Sum");
            foreach (var item in sales)
                rows.Add($"{item.Id},{item.CandyId},{item.Quantity},{item.Sum}");
            File.WriteAllLines("sale.csv",rows);
        }
        public void WriteJsonFile(List<Candy> candies, List<Sale> sales)
        {
            var value = new { candies, sales };
            string json = JsonSerializer.Serialize(value);
            File.WriteAllText("test.json", json);
        }
        public Rootobject ReadJsonFile()
        {
            var json = File.ReadAllText("test.json");
            return JsonSerializer.Deserialize<Rootobject>(json);
        }
    }
}
