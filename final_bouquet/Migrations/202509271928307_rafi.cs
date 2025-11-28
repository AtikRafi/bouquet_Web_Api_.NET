namespace final_bouquet.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class rafi : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.BouquetFlowers",
                c => new
                    {
                        Id = c.Int(nullable: false, identity: true),
                        BouquetId = c.Int(nullable: false),
                        FlowerId = c.Int(nullable: false),
                        Quantity = c.Int(nullable: false),
                        Price = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Bouquets", t => t.BouquetId, cascadeDelete: true)
                .ForeignKey("dbo.Flowers", t => t.FlowerId, cascadeDelete: true)
                .Index(t => t.BouquetId)
                .Index(t => t.FlowerId);
            
            CreateTable(
                "dbo.Bouquets",
                c => new
                    {
                        BouquetId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Description = c.String(maxLength: 250),
                        picture = c.String(),
                        TotalPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                        DeliveryDate = c.DateTime(nullable: false),
                        Paid = c.Boolean(nullable: false),
                    })
                .PrimaryKey(t => t.BouquetId);
            
            CreateTable(
                "dbo.Flowers",
                c => new
                    {
                        FlowerId = c.Int(nullable: false, identity: true),
                        Name = c.String(nullable: false, maxLength: 100),
                        Color = c.String(maxLength: 50),
                        UnitPrice = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.FlowerId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.BouquetFlowers", "FlowerId", "dbo.Flowers");
            DropForeignKey("dbo.BouquetFlowers", "BouquetId", "dbo.Bouquets");
            DropIndex("dbo.BouquetFlowers", new[] { "FlowerId" });
            DropIndex("dbo.BouquetFlowers", new[] { "BouquetId" });
            DropTable("dbo.Flowers");
            DropTable("dbo.Bouquets");
            DropTable("dbo.BouquetFlowers");
        }
    }
}
