using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable
namespace TaskHub.Infrastructure.Migrations;

public partial class AddTaskCompletionDate : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // UpdatedAt was also modified by edits: do not fabricate historical completion dates.
        migrationBuilder.AddColumn<DateTime>("CompletedAt", "Tasks",
            type: "timestamp with time zone", nullable: true);
        migrationBuilder.AddCheckConstraint("CK_Tasks_CompletedAtState", "Tasks",
            "\"CompletedAt\" IS NULL OR \"State\" = 1");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropCheckConstraint("CK_Tasks_CompletedAtState", "Tasks");
        migrationBuilder.DropColumn("CompletedAt", "Tasks");
    }
}
