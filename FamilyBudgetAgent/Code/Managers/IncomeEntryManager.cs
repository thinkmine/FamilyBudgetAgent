namespace FamilyBudgetAgent;

[ActivityDefinition("incomeentry-manager", true, Description =
"""
Use this to manage the people initiating a budget activitis in the system. 
""")]
internal partial class IncomeEntryManager : ActivityManager
{
    public override string IDProperty => "IncomeID";

    string ActivityName { get; } = "incomeentry";

    public override void InitializeManager(DataRecord state)
    {

    }

    public override Guid GetEntityID(DataRecord record)
    {
        return record.GetFieldValue<Guid>(IDProperty);
    }

    public override string GetEntityType()
    {
        return "Income Entry";
    }

    /// <summary>
    /// Called when loading the environment.  Here you can declare the
    /// activities that this manager can process
    /// </summary>
    protected override void OnRegisterActivities()
    {
        Register(new ActivityDefinition
        {
            ID = $"activity-{ActivityName}",
            DefaultViewID = $"list-{ActivityName.Plural}",
            ApplicationID = "familybudget-plugin",
            Label = $"{GetEntityType().Plural}",
            ActivityType = ActivityTypeCode.List,
            IconTag = "bi bi-cash-stack",
            Category = "Configure",
            Description = $"You can manage {GetEntityType().Plural} on this server from here.",
            RequiredRoleList = SecurityRole.Reader,
            Index = 0,
        });
    }
}
