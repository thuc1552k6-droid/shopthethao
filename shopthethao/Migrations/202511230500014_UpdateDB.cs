namespace shopthethao.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateDB : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.OrderItems", "Color", c => c.String());
            AddColumn("dbo.OrderItems", "Size", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.OrderItems", "Size");
            DropColumn("dbo.OrderItems", "Color");
        }
    }
}
