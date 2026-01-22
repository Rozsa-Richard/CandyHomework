using gyak.Models;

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
            var soldCandies = sales.GroupBy(s => s.CandyId, (i) => new { CandyId = i }); //befejezni
            Console.WriteLine(soldCandies);
        }
    }
}
