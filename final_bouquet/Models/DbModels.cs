using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace final_bouquet.Models
{
    public class Bouquet
    {
        [Key]
        public int BouquetId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(250)]
        public string Description { get; set; }
        public string picture { get; set; }

        public decimal TotalPrice { get; set; }

        // New fields
        public DateTime DeliveryDate { get; set; }
        public bool Paid { get; set; } // true = paid, false = not paid

        public virtual ICollection<BouquetFlower> BouquetFlowers { get; set; }
    }

    public class Flower
    {
        [Key]
        public int FlowerId { get; set; }

        [Required, StringLength(100)]
        public string Name { get; set; }

        [StringLength(50)]
        public string Color { get; set; }

        public decimal UnitPrice { get; set; }

        public virtual ICollection<BouquetFlower> BouquetFlowers { get; set; }
    }

    public class BouquetFlower
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Bouquet")]
        public int BouquetId { get; set; }

        [ForeignKey("Flower")]
        public int FlowerId { get; set; }

        public int Quantity { get; set; }
        public decimal Price { get; set; }



        public virtual Bouquet Bouquet { get; set; }
        public virtual Flower Flower { get; set; }
    }
    public class BouquetDbContex : DbContext
    {
        public DbSet<BouquetFlower> bouquetFlowers { get; set; }
        public DbSet<Bouquet> bouquets { get; set; }
        public DbSet<Flower> flowers { get; set; }
    }
}