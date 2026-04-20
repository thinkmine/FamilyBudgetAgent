namespace FamilyBudgetAgent;

[ActivityDefinition("budgetparticipant-manager", true, Description =
"""
Use this to manage the people initiating a budget activitis in the system. 
""")]
internal partial class BudgetParticipantManager : ActivityManager
{
    public override string IDProperty => "ParticipantID";

    string ActivityName { get; } = "budgetparticipant";

    public override string OnCustomFieldRenderRequested(string renderer_alias, DataRecord record)
    {
        var target_entity = record.As<Table_fb_BudgetParticipant>();
        return $"{target_entity.LastName}, {target_entity.FirstName}";
    }

    public override void InitializeManager(DataRecord state)
    {

    }

    public override Guid GetEntityID(DataRecord record)
    {
        return record.GetFieldValue<Guid>(IDProperty);
    }

    public override string GetEntityType()
    {
        return "Budget Participant";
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
            IconTag = "bi bi-person-circle",
            Category = "Configure",
            Description = $"You can manage {GetEntityType().Plural} on this server from here.",
            RequiredRoleList = SecurityRole.Reader,
            Index = 0,
        });
    }
}
