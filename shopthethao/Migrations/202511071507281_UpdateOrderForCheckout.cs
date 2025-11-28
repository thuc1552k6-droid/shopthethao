namespace shopthethao.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateOrderForCheckout : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Orders", "Subtotal", c => c.Decimal(nullable: false, storeType: "money"));
            AddColumn("dbo.Orders", "ShippingFee", c => c.Decimal(nullable: false, storeType: "money"));
            AddColumn("dbo.Orders", "Discount", c => c.Decimal(nullable: false, storeType: "money"));
            AddColumn("dbo.Orders", "CustomerName", c => c.String(nullable: false, maxLength: 150));
            AddColumn("dbo.Orders", "Phone", c => c.String(nullable: false, maxLength: 20));
            AddColumn("dbo.Orders", "ShippingAddress", c => c.String(nullable: false, maxLength: 300));
            AddColumn("dbo.Orders", "PaymentMethod", c => c.String(maxLength: 30));
            AddColumn("dbo.Orders", "PaymentStatus", c => c.String(maxLength: 30));
            AlterColumn("dbo.Orders", "Status", c => c.String(maxLength: 30));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Orders", "Status", c => c.String());
            DropColumn("dbo.Orders", "PaymentStatus");
            DropColumn("dbo.Orders", "PaymentMethod");
            DropColumn("dbo.Orders", "ShippingAddress");
            DropColumn("dbo.Orders", "Phone");
            DropColumn("dbo.Orders", "CustomerName");
            DropColumn("dbo.Orders", "Discount");
            DropColumn("dbo.Orders", "ShippingFee");
            DropColumn("dbo.Orders", "Subtotal");
        }
    }
}
