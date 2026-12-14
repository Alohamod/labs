namespace lab7
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using var context = new AppDbContext();

            context.Database.EnsureCreated();





            Category category_el = new Category
            {
                Name = "электроника"
            };

            context.Categories.Add(category_el);
            context.SaveChanges();

            Product product_el_1 = new Product
            {
                Name = "телефон",
                Price = 1488,
                CategoryID = category_el.Id
            };

            context.Products.Add(product_el_1);
            context.SaveChanges();





            Category category_hos = new Category
            {
                Name = "хозтовары"
            };

            context.Categories.Add(category_hos);
            context.SaveChanges();

            Product product_hos_1 = new Product
            {
                Name = "мыло",
                Price = 1488,
                CategoryID = category_hos.Id
            };

            context.Products.Add(product_hos_1);
            context.SaveChanges();
            Product product_hos_2 = new Product
            {
                Name = "веревка",
                Price = 1488,
                CategoryID = category_hos.Id
            };

            context.Products.Add(product_hos_2);
            context.SaveChanges();





            Category category_eda = new Category
            {
                Name = "еда"
            };

            context.Categories.Add(category_eda);
            context.SaveChanges();

            Product product_eda_1 = new Product
            {
                Name = "соль",
                Price = 1488,
                CategoryID = category_eda.Id
            };

            context.Products.Add(product_eda_1);
            context.SaveChanges();

            Product product_eda_2 = new Product
            {
                Name = "***",
                Price = 1488,
                CategoryID = category_eda.Id
            };

            context.Products.Add(product_eda_2);
            context.SaveChanges();


            var categories = context.Categories.ToList();
            foreach (var c in categories)
            {
                Console.WriteLine((c.Id, c.Name));
                var products = context.Products
                    .Where(p=> p.CategoryID == c.Id)
                    .ToList();
                foreach (var p in products)
                {
                    Console.WriteLine((p.Name, p.Price));
                }
            }

            product_eda_1.CategoryID = category_hos.Id;
            context.SaveChanges();



            context.Categories.Remove(category_hos);
            context.SaveChanges();

        }
    }
}
