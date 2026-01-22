using gyak.Models;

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
            var id = sales.Max(x => x.Id);
            Console.Write("Add meg a cukor id-ját: ");
            var candyId = int.Parse(Console.ReadLine());
            var candy = candies.SingleOrDefault(x => x.Id == candyId);
            Console.Write("Add meg a cukor darabszámát: ");
            var quantity = int.Parse(Console.ReadLine());
            if (quantity > candy.Stock)
                return null;
            var sum = candy.Price * quantity;
            return new Sale
            {
                Id = id + 1,
                CandyId = candyId,
                Quantity = quantity,
                Sum = sum,
            };
        }
        public List<Sale>? UpdateSale(List<Sale> sales, List<Candy> candies)
        {
            Console.Write("Add meg a frissíteni kívánt eladás id-ját: ");
            var id = int.Parse(Console.ReadLine());
            var sale = sales.SingleOrDefault(x => x.Id == id);
            Console.Write($"Add meg az új cukor id-ját ({sale.CandyId}): ");
            var candyId = int.Parse(Console.ReadLine());
            var candy = candies.SingleOrDefault(x => x.Id == candyId);
            Console.Write($"Add meg a cukor új darabszámát ({sale.Quantity}): ");
            var quantity = int.Parse(Console.ReadLine());
            if (quantity - sale.Quantity > candy.Stock)
                return null;
            var sum = candy.Price * quantity;
            var updated = new Sale { Id = id, CandyId = candyId, Quantity = quantity, Sum = sum };
            sales.Remove(sale);
            sales.Add(updated);
            return sales;
        }
        public List<Sale> DeleteSale(List<Sale> sales)
        {
            Console.Write("Add meg a törölni kívánt eladás id-ját: ");
            var id = int.Parse(Console.ReadLine());
            var sale = sales.FirstOrDefault(x => x.Id == id);
            if (sale != null)
                sales.Remove(sale);
            else
                Console.WriteLine("Nincs ilyen cukor");
            return sales;
        }
    }
}
