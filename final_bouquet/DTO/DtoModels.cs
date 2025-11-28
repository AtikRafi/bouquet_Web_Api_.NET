using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace final_bouquet.DTO
{
    public class FlowerItemDto
    {
        public int FlowerItemID { get; set; }
        public string Name { get; set; }       
        public string Color { get; set; }
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
    }

    public class BouquetDto
    {
        public int BouquetID { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Picture { get; set; }
        public decimal TotalPrice { get; set; }
        public DateTime DeliveryDate { get; set; }
        public bool Paid { get; set; } 
        public List<FlowerItemDto> Flowers { get; set; }
    }
}