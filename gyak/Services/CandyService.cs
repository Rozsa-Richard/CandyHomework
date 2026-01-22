using gyak.Models;

namespace gyak.Services
{
    public class CandyService
    {
        public void ListCandies(List<Candy> candies)
        {
            foreach (var item in candies)
            {
                Console.WriteLine($"  Id: {item.Id} Név: {item.Name} Ár: {item.Price} Raktár: {item.Stock}");
            }
        }
        public Candy AddCandy(List<Candy> candies)
        {
            var id = candies.Max(x => x.Id);
            Console.Write("Add meg a cukor nevét: ");
            var name = Console.ReadLine();
            Console.Write("Add meg a cukor árát: ");
            var price = Console.ReadLine();
            Console.Write("Add meg a cukor raktárát: ");
            var stock = Console.ReadLine();
            return new Candy
            {
                Id = id+1,
                Name = name,
                Price = int.Parse(price),
                Stock = int.Parse(stock),
            };
        }
        public List<Candy> UpdateCandy(List<Candy> candies)
        {
            Console.Write("Add meg a fríssíteni kívánt cukor id-ját: ");
            var id = int.Parse(Console.ReadLine());
            var candy = candies.FirstOrDefault(x => x.Id == id);
            if (candy == null)
            {
                Console.WriteLine("Nincs ilyen cukor");
                return candies;
            }
            Console.Write($"Add meg az új nevét ({candy.Name}): ");
            var name = Console.ReadLine();
            Console.Write($"Add meg az új árát ({candy.Price}): ");
            var price = int.Parse(Console.ReadLine());
            Console.Write($"Add meg az új készletet ({candy.Stock}): ");
            var stock = int.Parse(Console.ReadLine());
            var updated = new Candy { Id = id, Name = name, Price = price, Stock = stock };
            candies.Remove(candy);
            candies.Add(updated);
            return candies;
        }
        public List<Candy> DeleteCandy(List<Candy> candies) 
        {
            Console.Write("Add meg a törölni kívánt cukor id-ját: ");
            var id = int.Parse(Console.ReadLine());
            var candy = candies.FirstOrDefault(x => x.Id == id);
            if (candy != null)
                candies.Remove(candy);
            else
                Console.WriteLine("Nincs ilyen cukor");
            return candies;
        }
    }
}
