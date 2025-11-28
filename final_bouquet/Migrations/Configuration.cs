namespace final_bouquet.Migrations
{
    using final_bouquet.Models;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<final_bouquet.Models.BouquetDbContex>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = false;
        }

        protected override void Seed(final_bouquet.Models.BouquetDbContex context)
        {
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data.
            var flowers = new List<Flower>
            {
                new Flower { Name = "Rose", Color = "Red", UnitPrice = 2.5M },
                new Flower { Name = "Lily", Color = "White", UnitPrice = 3.0M },
                new Flower { Name = "Tulip", Color = "Pink", UnitPrice = 1.8M },
                new Flower { Name = "Orchid", Color = "Purple", UnitPrice = 4.0M }
            };
            flowers.ForEach(f => context.flowers.Add(f));
            context.SaveChanges();

            // 2️⃣ Add Bouquets
            var bouquet1 = new Bouquet
            {
                Name = "Romantic Delight",
                Description = "Red roses and white lilies",
                picture = "romantic_delight.jpg",
                DeliveryDate = DateTime.Now.AddDays(3), // safe future date
                Paid = false,
                TotalPrice = 0,
                BouquetFlowers = new List<BouquetFlower>()
            };

            var bouquet2 = new Bouquet
            {
                Name = "Spring Surprise",
                Description = "Pink tulips and purple orchids",
                picture = "spring_surprise.jpg",
                DeliveryDate = DateTime.Now.AddDays(5), // safe future date
                Paid = true,
                TotalPrice = 0,
                BouquetFlowers = new List<BouquetFlower>()
            };

            // 3️⃣ Add BouquetFlowers and calculate prices
            bouquet1.BouquetFlowers.Add(new BouquetFlower
            {
                Flower = flowers[0], // Rose
                Quantity = 10,
                Price = 10 * flowers[0].UnitPrice
            });
            bouquet1.BouquetFlowers.Add(new BouquetFlower
            {
                Flower = flowers[1], // Lily
                Quantity = 5,
                Price = 5 * flowers[1].UnitPrice
            });
            bouquet1.TotalPrice = 10 * flowers[0].UnitPrice + 5 * flowers[1].UnitPrice;

            bouquet2.BouquetFlowers.Add(new BouquetFlower
            {
                Flower = flowers[2], // Tulip
                Quantity = 8,
                Price = 8 * flowers[2].UnitPrice
            });
            bouquet2.BouquetFlowers.Add(new BouquetFlower
            {
                Flower = flowers[3], // Orchid
                Quantity = 3,
                Price = 3 * flowers[3].UnitPrice
            });
            bouquet2.TotalPrice = 8 * flowers[2].UnitPrice + 3 * flowers[3].UnitPrice;

            // 4️⃣ Add bouquets to context
            context.bouquets.Add(bouquet1);
            context.bouquets.Add(bouquet2);

            context.SaveChanges();
        }
    }
    
}
