namespace shopthethao.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class Sync_Models : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Products", "ColorOptions", c => c.String(maxLength: 500));
            AddColumn("dbo.Products", "SizeOptions", c => c.String(maxLength: 500));
            AddColumn("dbo.Products", "Specs", c => c.String());
        }
        
        public override void Down()
        {
            DropColumn("dbo.Products", "Specs");
            DropColumn("dbo.Products", "SizeOptions");
            DropColumn("dbo.Products", "ColorOptions");
        }
    }
}
