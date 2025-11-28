namespace shopthethao.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddOrderStatusHistoryFields : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.OrderStatusHistories", "FromStatus", c => c.Int(nullable: false));
            AddColumn("dbo.OrderStatusHistories", "ToStatus", c => c.Int(nullable: false));
            AddColumn("dbo.OrderStatusHistories", "ChangedByUserId", c => c.String());
            AddColumn("dbo.OrderStatusHistories", "ChangedAt", c => c.DateTime(nullable: false));
        }
        
        public override void Down()
        {
            DropColumn("dbo.OrderStatusHistories", "ChangedAt");
            DropColumn("dbo.OrderStatusHistories", "ChangedByUserId");
            DropColumn("dbo.OrderStatusHistories", "ToStatus");
            DropColumn("dbo.OrderStatusHistories", "FromStatus");
        }
    }
}
