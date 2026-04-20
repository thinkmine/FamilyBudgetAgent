using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using System;
using System.Data;
using Microsoft.Data.SqlClient;
using Zaria.Data;

//Data Context Auto Generated
public partial class FamilyBudgetDataContext : DbContext
{
    public string ConnectionString { get; private set; }

    public FamilyBudgetDataContext(string connection_string)
    {
        ConnectionString = connection_string;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);
        optionsBuilder.UseSqlServer(ConnectionString, x => x.EnableRetryOnFailure());
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<Table_sys_database_firewall_rules>().HasNoKey();
    }

    public DbSet<Table_fb_BudgetParticipant> fb_BudgetParticipants { get; set; }
public DbSet<Table_fb_ExpenseEntry> fb_ExpenseEntries { get; set; }
public DbSet<Table_fb_IncomeEntry> fb_IncomeEntries { get; set; }
public DbSet<Table_fb_IncomeSource> fb_IncomeSources { get; set; }
public DbSet<Table_fb_BudgetAccount> fb_BudgetAccounts { get; set; }
public DbSet<Table_sys_database_firewall_rules> sys_database_firewall_ruleses { get; set; }
public DbSet<Table_dbo_ContactRequest> dbo_ContactRequests { get; set; }
public DbSet<Table_dbo_ContactRequest_Question> dbo_ContactRequest_Questions { get; set; }
public DbSet<Table_dbo_AppUsageLog> dbo_AppUsageLogs { get; set; }


    
}


[Table("BudgetParticipant", Schema="fb"), PrimaryKey("ParticipantID")]
public partial class Table_fb_BudgetParticipant
{
    
public Guid @ParticipantID { get; set; } 

public Guid @AccountID { get; set; } 

public string @FirstName { get; set; } 

public string @LastName { get; set; } 

public string @Email { get; set; } 

public string @Passcode { get; set; } 

public double @YearlyBudget { get; set; } 

public DateTimeOffset @CreateDate { get; set; } 

}

[Table("ExpenseEntry", Schema="fb"), PrimaryKey("EntryID")]
public partial class Table_fb_ExpenseEntry
{
    
public Guid @EntryID { get; set; } 

public string @Reason { get; set; } 

public string @Category { get; set; } 

public double @Amount { get; set; } 

public Guid @AccountID { get; set; } 

public Guid @ParticipantID { get; set; } 

public DateTimeOffset @CreateDate { get; set; } 

public bool @Exclude { get; set; } 

public string @Notes { get; set; } 

}

[Table("IncomeEntry", Schema="fb"), PrimaryKey("IncomeID")]
public partial class Table_fb_IncomeEntry
{
    
public Guid @IncomeID { get; set; } 

public Guid @IncomeSourceID { get; set; } 

public Guid @AccountID { get; set; } 

public Guid @ParticipantID { get; set; } 

public double @Amount { get; set; } 

public string @Note { get; set; } 

public string @Category { get; set; } 

public DateTimeOffset @CreateDate { get; set; } 

}

[Table("IncomeSource", Schema="fb"), PrimaryKey("IncomeSourceID")]
public partial class Table_fb_IncomeSource
{
    
public Guid @IncomeSourceID { get; set; } 

public string @Name { get; set; } 

public string @Description { get; set; } 

public Guid @AccountID { get; set; } 

public Guid @ParticipantID { get; set; } 

public DateTimeOffset @CreateDate { get; set; } 

}

[Table("BudgetAccount", Schema="fb"), PrimaryKey("AccountID")]
public partial class Table_fb_BudgetAccount
{
    
public Guid @AccountID { get; set; } 

public string @AccountName { get; set; } 

public string @Description { get; set; } 

public DateTimeOffset @CreateDate { get; set; } 

}

[Table("database_firewall_rules", Schema="sys")]
public partial class Table_sys_database_firewall_rules
{
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
public int @id { get; set; } 

public string @name { get; set; } 

public string @start_ip_address { get; set; } 

public string @end_ip_address { get; set; } 

public DateTime @create_date { get; set; } 

public DateTime @modify_date { get; set; } 

}

[Table("ContactRequest", Schema="dbo"), PrimaryKey("RequestID")]
public partial class Table_dbo_ContactRequest
{
    
public Guid @RequestID { get; set; } 

public string @FirstName { get; set; } 

public string @LastName { get; set; } 

public string @Phone { get; set; } 

public string @EmailAddress { get; set; } 

public string @Company { get; set; } 

public string @CompanyWebsite { get; set; } 

public string @Position { get; set; } 

public string @InitialContactReason { get; set; } 

public bool @IsDemoRequest { get; set; } 

public DateTimeOffset @CreateDate { get; set; } 

public DateTimeOffset? @LastContactDate { get; set; } 

public string @ContactedBy { get; set; } 

public string @LeadOriginator { get; set; } 

public string @HandedOffTo { get; set; } 

public string @ContactTimePreference { get; set; } 

public string @EmailVerificationCoe { get; set; } 

public bool @IsEmailVerified { get; set; } 

public string @Site { get; set; } 

}

[Table("ContactRequest_Question", Schema="dbo"), PrimaryKey("QuestionID")]
public partial class Table_dbo_ContactRequest_Question
{
    
public Guid @QuestionID { get; set; } 

public Guid @RequestID { get; set; } 

public string @EmailAddress { get; set; } 

public string @Question { get; set; } 

public string @AnswerGiven { get; set; } 

public DateTimeOffset @CrreateDate { get; set; } 

}

[Table("AppUsageLog", Schema="dbo"), PrimaryKey("UsageID")]
public partial class Table_dbo_AppUsageLog
{
    
public Guid @UsageID { get; set; } 

public string @AppName { get; set; } 

public string @AppVersion { get; set; } 

public string @ClientInfo { get; set; } 

public DateTimeOffset @CreateDate { get; set; } 

}
