using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Bsol.Business.Template.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class data : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"                 
            insert into  ""Account""(""id"",""AccountNumber"",""Balance"",""UpdatedAt"")  values('1f09ba74-0e7a-40f8-9c66-569859c3cf28', '987654321', 500, '2026-03-05');
   insert into  ""Account""(""id"",""AccountNumber"",""Balance"",""UpdatedAt"")  values( '2f09ba74-0e7a-40f8-9c66-569859c3cf28','987123456', 2000, '2026-03-05');
insert into  ""Account""(""id"",""AccountNumber"",""Balance"",""UpdatedAt"")  values( '3f09ba74-0e7a-40f8-9c66-569859c3cf28','123765489', 100, '2026-03-05');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DELETE TABLE DELETE FROM ""Account""");
        }
    }
}
