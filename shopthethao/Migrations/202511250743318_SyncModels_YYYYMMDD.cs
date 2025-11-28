namespace shopthethao.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class SyncModels_YYYYMMDD : DbMigration
    {
        public override void Up()
        {
            // 0) Tạo bảng lịch sử trạng thái
            CreateTable(
                "dbo.OrderStatusHistories",
                c => new
                {
                    Id = c.Int(nullable: false, identity: true),
                    OrderId = c.Int(nullable: false),
                    Status = c.Int(nullable: false),
                    CreatedAt = c.DateTime(nullable: false),
                    Note = c.String(maxLength: 500),
                })
                .PrimaryKey(t => t.Id)
                .ForeignKey("dbo.Orders", t => t.OrderId, cascadeDelete: true)
                .Index(t => t.OrderId);

            // 1) Thêm cột tạm kiểu int
            AddColumn("dbo.Orders", "StatusTemp", c => c.Int());

            // 2) Chuyển dữ liệu string -> int
            Sql(@"
                UPDATE dbo.Orders
                SET StatusTemp =
                    CASE
                        WHEN Status = 'New' THEN 0
                        WHEN Status = 'Confirmed' THEN 1
                        WHEN Status = 'Processing' THEN 2
                        WHEN Status = 'Packed' THEN 3
                        WHEN Status = 'Shipped' THEN 4
                        WHEN Status = 'Delivered' THEN 5
                        WHEN Status = 'Cancelled' THEN 6
                        ELSE 0
                    END
            ");

            // 3) Không để NULL
            Sql("UPDATE dbo.Orders SET StatusTemp = 0 WHERE StatusTemp IS NULL");

            // 4) Xóa cột string cũ, rename temp -> Status
            DropColumn("dbo.Orders", "Status");
            RenameColumn("dbo.Orders", "StatusTemp", "Status");

            // 5) Đặt NOT NULL
            AlterColumn("dbo.Orders", "Status", c => c.Int(nullable: false));
        }

        public override void Down()
        {
            // Reverse: int -> string
            AddColumn("dbo.Orders", "StatusTempString", c => c.String(maxLength: 30));

            Sql(@"
                UPDATE dbo.Orders
                SET StatusTempString =
                    CASE Status
                        WHEN 0 THEN 'New'
                        WHEN 1 THEN 'Confirmed'
                        WHEN 2 THEN 'Processing'
                        WHEN 3 THEN 'Packed'
                        WHEN 4 THEN 'Shipped'
                        WHEN 5 THEN 'Delivered'
                        WHEN 6 THEN 'Cancelled'
                        ELSE 'New'
                    END
            ");

            DropColumn("dbo.Orders", "Status");
            RenameColumn("dbo.Orders", "StatusTempString", "Status");
            AlterColumn("dbo.Orders", "Status", c => c.String(maxLength: 30));

            DropForeignKey("dbo.OrderStatusHistories", "OrderId", "dbo.Orders");
            DropIndex("dbo.OrderStatusHistories", new[] { "OrderId" });
            DropTable("dbo.OrderStatusHistories");
        }
    }
}
