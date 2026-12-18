using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace TaskHub.Infrastructure.Migrations;

public partial class AddAutomaticPrioritization : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Previous version stored task times without zone; treat them as Kyiv wall-clock times.
        migrationBuilder.Sql("""
            DO $$ BEGIN
                IF EXISTS (SELECT 1 FROM "Tasks" WHERE length("Title") > 100) THEN
                    RAISE EXCEPTION 'TaskHub: shorten existing task titles to 100 characters before migrating.';
                END IF;
            END $$;
            ALTER TABLE "Tasks"
              ALTER COLUMN "CreatedAt" TYPE timestamptz USING "CreatedAt" AT TIME ZONE 'Europe/Kyiv',
              ALTER COLUMN "UpdatedAt" TYPE timestamptz USING "UpdatedAt" AT TIME ZONE 'Europe/Kyiv',
              ALTER COLUMN "DeadLine" TYPE timestamptz USING "DeadLine" AT TIME ZONE 'Europe/Kyiv';
            """);
        migrationBuilder.AlterColumn<string>("Title", "Tasks", "character varying(100)", maxLength: 100,
            nullable: false, oldClrType: typeof(string), oldType: "character varying(200)", oldMaxLength: 200);
        migrationBuilder.AddColumn<int>("EstimatedMinutes", "Tasks", type: "integer", nullable: true);
        migrationBuilder.AddColumn<int>("Importance", "Tasks", type: "integer", nullable: true);
        migrationBuilder.AddColumn<int>("Consequences", "Tasks", type: "integer", nullable: true);
        migrationBuilder.AddCheckConstraint("CK_Tasks_EstimatedMinutes", "Tasks", "\"EstimatedMinutes\" IS NULL OR \"EstimatedMinutes\" > 0");
        migrationBuilder.AddCheckConstraint("CK_Tasks_Importance", "Tasks", "\"Importance\" IS NULL OR \"Importance\" BETWEEN 1 AND 5");
        migrationBuilder.AddCheckConstraint("CK_Tasks_Consequences", "Tasks", "\"Consequences\" IS NULL OR \"Consequences\" BETWEEN 1 AND 5");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint("CK_Tasks_EstimatedMinutes", "Tasks");
        migrationBuilder.DropCheckConstraint("CK_Tasks_Importance", "Tasks");
        migrationBuilder.DropCheckConstraint("CK_Tasks_Consequences", "Tasks");
        migrationBuilder.DropColumn("EstimatedMinutes", "Tasks");
        migrationBuilder.DropColumn("Importance", "Tasks");
        migrationBuilder.DropColumn("Consequences", "Tasks");
        migrationBuilder.AlterColumn<string>("Title", "Tasks", "character varying(200)", maxLength: 200,
            nullable: false, oldClrType: typeof(string), oldType: "character varying(100)", oldMaxLength: 100);
        migrationBuilder.Sql("""
            ALTER TABLE "Tasks"
              ALTER COLUMN "CreatedAt" TYPE timestamp without time zone USING "CreatedAt" AT TIME ZONE 'Europe/Kyiv',
              ALTER COLUMN "UpdatedAt" TYPE timestamp without time zone USING "UpdatedAt" AT TIME ZONE 'Europe/Kyiv',
              ALTER COLUMN "DeadLine" TYPE timestamp without time zone USING "DeadLine" AT TIME ZONE 'Europe/Kyiv';
            """);
    }
}
