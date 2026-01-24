using gyak.Models;
using System.Threading.Channels;

namespace gyak.Services
{
    public class StatService
    {
        public void MostSoldCandy(List<Sale> sales, List<Candy> candies)
        {
            var soldCandies = sales.GroupBy(s => s.CandyId, s => s.Quantity, (id,q) => new {Id=id, Q= q.Sum() });
            var mostSold = soldCandies.FirstOrDefault(y => y.Q == soldCandies.Max(x => x.Q));
            Console.WriteLine($"   A legtöbbet eladott cukor: {candies.Single(x => x.Id == mostSold.Id).Name} amiből {mostSold.Q} db kelt el");
        }
        public void NotSoldCandies(List<Sale> sales, List<Candy> candies)
        {
            var soldCandies = sales.Select(s => s.CandyId).Distinct().ToList();
            if (soldCandies.Count() == candies.Count())
                Console.WriteLine("Minden cukorból adtunk el!");
            else
            {
                Console.WriteLine("Nem eladott cukrok: ");
                foreach (var item in candies)
                {
                    if (!soldCandies.Contains(item.Id))
                        Console.WriteLine($" {item.Name}");
                }
            }
        }
        public void AllIncome(List<Sale> sales) => Console.WriteLine($"Összes bevétel: {sales.Sum(x => x.Sum)}");
    }
}
