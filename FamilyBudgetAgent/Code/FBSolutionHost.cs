using Microsoft.Extensions.Configuration;
using System.Reflection;

[
    assembly: AIPlugin("Calabash Agent", """
    You are a helpful financial manager Agent that assists users in managing
    their family budget.
    The list of things you do are:
    - Respond to emails, and texts from customers regarding
        - managing financial information about a person
        - answering general questions about finance and finance planning
        - input finance information like expenses, income sources, and income entries
        - managing and reporting on users of the systems
    
    """, Version = FBSolutionHost.ProductVersion),
    ActivityPlugin("Family Budget", typeof(FBSolutionHost), Version = FBSolutionHost.ProductVersion),
    AssemblyVersion(FBSolutionHost.ProductVersion)
]


namespace FamilyBudgetAgent;



public class FBSolutionHost : SolutionHost
{
    internal static string ConnectionString { get; } = "Server=tcp:thinkmine.database.windows.net,1433;Initial Catalog=thinkminedb;Persist Security Info=False;User ID=thinkmineadmin;Password=sa@Zaria2025;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;";

    public const string ProductName = "Family Budget";

    public const string ProductVersion = "1.0.37";
    internal static List<string> ExpenseCategory { get; } = [
        "Home Food", 
        "Outside Food",
        "Clothing",
        "Entertainment",
        "House",
        "Car",
        "Energy",
        "Telecom",
        "Equipment",
        "House care",
        "Yard care"];

    public static FamilyBudgetDataContext DAL
    {
        get
        {
            return new FamilyBudgetDataContext(ConnectionString);
        }
    }


    protected override SolutionDefinition OnLoadSolution(IConfiguration configuration)
    {
        var solution = new SolutionDefinition();
        solution.ID = "solution-familybudget";
        solution.ModelID = Guid.Parse("{C9EBC339-A2E6-4512-BC52-E14C471BDE10}");
        solution.Name = "Family Budget";
        solution.Title = "Family Budget";
        solution.Description = """
            Family budget
            """;

        solution.Apps.Add(new ApplicationDefinition
        {
            ID = "familybudget-plugin",
            Name = "Family Budget",
            Description = """
            Family budget
            """,
            Title = "Family Budget Agent",
        });
        return solution;
    }

}