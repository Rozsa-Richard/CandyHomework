using gyak.Models;
using System.Net.WebSockets;
using System.Xml;

namespace gyak.Services
{
    public class SaleService
    {
        public void ListSales(List<Sale> sales, List<Candy> candies)
        {
            foreach (var item in sales)
            {
                Console.WriteLine($"  Id: {item.Id} Cukor: {candies.FirstOrDefault(x => x.Id == item.CandyId).Name} Darabszám: {item.Quantity} Összesen: {item.Sum}");
            }
        }
        public Sale? AddSale(List<Sale> sales, List<Candy> candies)
        {
            int cid = 0;
            Candy candy;
            while (true)
            {
                Console.Write("Add meg a cukor id-ját: ");
                var check = int.TryParse(Console.ReadLine(), out cid );
                if (check)
                {
                    candy = candies.FirstOrDefault(x => x.Id == cid);
                    if (candy == null)
                        Console.WriteLine("Nincs ilyen cukor, próbáld újra!");
                    else
                        break;
                }
                Console.WriteLine("Számot kell megadni, Próbáld újra!");
            }
            int quantity = 0;
            while (true)
            {
                Console.Write("Add meg a cukor darabszámát: ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out quantity );
                if (check)
                {
                    if (quantity > 0)
                        break;
                    Console.WriteLine("0-nál nagyobbat kell megadni, Próbáld újra!");
                }
                else
                    Console.WriteLine("Számot kell megadni, Próbáld újra!");
            }
            if (quantity > candy.Stock)
                return null;
            var sum = candy.Price * quantity;
            var id = sales.Max(x => x.Id);
            return new Sale
            {
                Id = id + 1,
                CandyId = cid,
                Quantity = quantity,
                Sum = sum,
            };
        }
        public List<Sale>? UpdateSale(List<Sale> sales, List<Candy> candies)
        {
            int id = 0;
            Sale sale;
            while (true)
            {
                Console.Write("Add meg a frissíteni kívánt eladás id-ját: ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out id);
                if (check)
                {
                    sale = sales.FirstOrDefault(x => x.Id == id);
                    if (sale != null)
                        break;
                    Console.WriteLine("Nincs ilyen eladás, Próbáld újra!");
                }
                else
                    Console.WriteLine("Számot adj meg, Próbáld újra!");
            }
            int cid = 0;
            Candy candy;
            while (true)
            {
                Console.Write($"Add meg az új cukor id-ját ({sale.CandyId}): ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out cid);
                if (check)
                {
                    candy = candies.FirstOrDefault(x => x.Id == id);
                    if (candy == null)
                        Console.WriteLine("Nincs ilyen cukor, próbáld újra!");
                    else
                        break;
                }
                Console.WriteLine("Számot adj meg. Próbáld újra!");
            }
            int quantity = 0;
            while (true)
            {
                Console.Write($"Add meg a cukor új darabszámát ({sale.Quantity}): ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out quantity);
                if (check)
                {
                    if (quantity > 0)
                        break;
                    Console.WriteLine("0-nál nagyobbat kell megadni, Próbáld újra!");
                }
                else
                    Console.WriteLine("Számot kell megadni, Próbáld újra!");
            }
            if (quantity - sale.Quantity > candy.Stock)
                return null;
            var sum = candy.Price * quantity;
            var updated = new Sale { Id = id, CandyId = cid, Quantity = quantity, Sum = sum };
            sales.Remove(sale);
            sales.Add(updated);
            return sales;
        }
        public List<Sale> DeleteSale(List<Sale> sales)
        {
            int id = 0;
            Sale sale;
            while (true)
            {
                Console.Write("Add meg a törölni kívánt eladás id-ját: ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out id);
                if (check)
                {
                    sale = sales.FirstOrDefault(x => x.Id == id);
                    if (sale != null)
                        break;
                    Console.WriteLine("Nincs ilyen eladás, Próbáld újra!");
                }
                else
                    Console.WriteLine("Számot adj meg, Próbáld újra!");
            }
            sales.Remove(sale);
            return sales;
        }
    }
}
