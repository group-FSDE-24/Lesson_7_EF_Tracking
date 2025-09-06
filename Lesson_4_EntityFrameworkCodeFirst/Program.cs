using Lesson_4_EntityFrameworkCodeFirst.Context;

namespace Lesson_4_EntityFrameworkCodeFirst;

class Program
{
    static void Main(string[] args)
    {
        var context = new AppDbContext();

        foreach (var product in context.Products.ToList())
        {
            Console.WriteLine(product.Name);

        }
    }
}