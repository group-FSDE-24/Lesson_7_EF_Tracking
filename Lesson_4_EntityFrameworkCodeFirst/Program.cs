using Lesson_4_EntityFrameworkCodeFirst.Context;
using Lesson_4_EntityFrameworkCodeFirst.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections;
using System.Threading.Tasks;

namespace Lesson_4_EntityFrameworkCodeFirst;

class Program
{
    static async Task Main(string[] args)
    {
        var context = new AppDbContext();

        // foreach (var product in context.Products.ToList())
        // {
        //     Console.WriteLine($"{context.Entry(product).State} {product.Name}");
        // }

        var product1 = context.Products.First();
        Console.WriteLine($"{context.Entry(product1).State} {product1.Name}");

        // Modified
        product1.UnitPrice = 9174;
        Console.WriteLine($"{context.Entry(product1).State} {product1.Name}");

        context.Entry(product1).State = EntityState.Modified;

        await context.SaveChangesAsync();
        IEnumerable
        Console.WriteLine("Successfully update");

        // No tracking qala qala datani deyisim





    }
}