using gyak.Models;

namespace gyak.Services
{
    public class CandyService
    {
        public void ListCandies(List<Candy> candies)
        {
            foreach (var c in candies)
                Console.WriteLine($"  Id: {c.Id} Név: {c.Name} Ár: {c.Price} Raktár: {c.Stock}");
        }
        public Candy AddCandy(List<Candy> candies)
        {
            var id = candies.Max(x => x.Id);
            Console.Write("Add meg a cukor nevét: ");
            var name = Console.ReadLine();
            int price = 0;
            while (true) {
                Console.Write("Add meg a cukor árát: ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out price);
                if (check)
                    if (price > 0)
                        break;
                    else
                        Console.WriteLine("0-nál nagyobbat adj meg, próbáld újra!");
                Console.WriteLine("Számot adj meg, próbáld újra");
            }
            int stock = 0;
            while (true) {
                Console.Write("Add meg a cukor raktárát: ");
                var rl = Console.ReadLine();
                var check = int.TryParse (rl, out stock);
                if (check)
                    if (stock > 0)
                        break;
                    else
                        Console.WriteLine("0-nál nagyobbat adj meg, próbáld újra!");
                Console.WriteLine("Számot adj meg, próbáld újra");
            }
            return new Candy
            {
                Id = id+1,
                Name = name,
                Price =  price,
                Stock = stock,
            };
        }
        public List<Candy> UpdateCandy(List<Candy> candies)
        {
            int id = 0;
            Candy candy;
            while (true) {
                Console.Write("Add meg a fríssíteni kívánt cukor id-ját: ");
                var rl = Console.ReadLine();
                var check =int.TryParse(rl, out id);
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
            Console.Write($"Add meg az új nevét ({candy.Name}): ");
            var name = Console.ReadLine();
            int price = 0;
            while (true)
            {
                Console.Write($"Add meg az új árát ({candy.Price}): ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out price);
                if ( check )
                    if (price > 0)
                        break;
                    else
                        Console.WriteLine("0-nál nagyobbat adj meg, próbáld újra!");
                Console.WriteLine("Számot adj meg, próbáld újra");
            }
            int stock = 0;
            while (true)
            {
                Console.Write($"Add meg az új készletet ({candy.Stock}): ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out stock);
                if (check)
                    if (stock > 0)
                        break;
                    else
                        Console.WriteLine("0-nál nagyobbat adj meg, próbáld újra!");
                Console.WriteLine("Számot adj meg, próbáld újra");
            }
            var updated = new Candy { Id = id, Name = name, Price = price, Stock = stock };
            candies.Remove(candy);
            candies.Add(updated);
            return candies;
        }
        public List<Candy> DeleteCandy(List<Candy> candies) 
        {
            int id = 0;
            Candy candy;
            while (true)
            {
                Console.Write("Add meg a törölni kívánt cukor id-ját: ");
                var rl = Console.ReadLine();
                var check = int.TryParse(rl, out id );
                if (check)
                {
                    candy = candies.FirstOrDefault(x => x.Id == id);
                    if (candy != null)
                        break;
                    Console.WriteLine("Nincs ilyen cukorka! Próbáld újra!");
                }
                else
                    Console.WriteLine("Számot adj meg. Próbáld újra!");
            }
            candies.Remove(candy);
            return candies;
        }
    }
}
