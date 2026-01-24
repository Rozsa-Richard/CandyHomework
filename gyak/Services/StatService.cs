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
            Console.WriteLine($"   A legtöbbet eladott cukor: {candies.FirstOrDefault(x => x.Id == mostSold.Id).Name ?? "Nem található"} amiből {mostSold.Q} db kelt el");
        }
        public void NotSoldCandies(List<Sale> sales, List<Candy> candies)
        {
            var soldCandies = sales.Select(s => s.CandyId).Distinct().ToList();
            if (soldCandies.Count() == candies.Count())
                Console.WriteLine("Minden cukorból adtunk el!");
            else
            {
                Console.Write("Nem eladott cukrok: ");
                candies.ForEach(c => { Console.Write(!soldCandies.Contains(c.Id) ? c.Name + " " : ""); });
                Console.WriteLine("");
            }
        }
        public void AllIncome(List<Sale> sales) => Console.WriteLine($"Összes bevétel: {sales.Sum(x => x.Sum)}");
    }
}
