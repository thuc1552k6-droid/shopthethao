namespace shopthethao.Migrations
{
    using System;
    using System.Data.Entity.Migrations;

    public partial class UpdateOrderTables : DbMigration
    {
        public override void Up()
        {
            // ProductName không tồn tại trong DB, nên không drop.
            // Nếu bạn thực sự muốn drop, hãy tạo column trước ở DB rồi drop,
            // hoặc sửa migration cho phù hợp. Hiện comment để migration chạy.
            // DropColumn("dbo.OrderItems", "ProductName");
        }

        public override void Down()
        {
            // Nếu muốn phục hồi, có thể giữ AddColumn để rollback.
            AddColumn("dbo.OrderItems", "ProductName", c => c.String());
        }
    }
}
