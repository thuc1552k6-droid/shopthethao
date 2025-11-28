namespace shopthethao.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateOrderModels : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Orders", "Email", c => c.String(maxLength: 100));
            AddColumn("dbo.Orders", "VoucherCode", c => c.String(maxLength: 50));
            AddColumn("dbo.Orders", "ShippingMethod", c => c.String(maxLength: 30));
        }
        
        public override void Down()
        {
            DropColumn("dbo.Orders", "ShippingMethod");
            DropColumn("dbo.Orders", "VoucherCode");
            DropColumn("dbo.Orders", "Email");
        }
    }
}
