using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Identity.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    // The audit table is append-only: the application's login may read and insert, never change or delete.
    public partial class AuditAppendOnly : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // erp_app is the login the running application uses in production.
            // On a developer machine that login usually doesn't exist, so the statement is skipped.
            migrationBuilder.Sql("""
            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'erp_app') THEN
                    REVOKE UPDATE, DELETE, TRUNCATE ON identity."AuditEntries" FROM erp_app;
                END IF;
            END $$;
            """);
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
            DO $$
            BEGIN
                IF EXISTS (SELECT 1 FROM pg_roles WHERE rolname = 'erp_app') THEN
                    GRANT UPDATE, DELETE, TRUNCATE ON identity."AuditEntries" TO erp_app;
                END IF;
            END $$;
            """);
        }
    }
}
