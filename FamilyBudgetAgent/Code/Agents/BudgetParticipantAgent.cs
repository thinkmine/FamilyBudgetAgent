namespace FamilyBudgetAgent;

/**
 *  - Get me the details of a budget participant
 *  - Get me the list of participants based on some criteria
 *  - Create a new budget participant
 *  - Remove a budge participant
 *  - Set budget amount for a given participant
 */
internal class BudgetParticipantAgent : LocalAIAgent
{
    void Notify(string target, string message)
    {
        NotifyHost(target.GuidValue, message);
    }


    
    /// <summary>
    /// Creates a new budget participant
    /// </summary>
    /// <param name="participant"></param>
    /// <returns></returns>
    [Skill("Call when you need to create a budget participant", ParameterType = typeof(ParticipantInfo))]
    
    async public Task<SkillResponse> CreateParticipant(ParticipantInfo participant)
    {
        Notify(nameof(CreateParticipant), $"I'll attempt to create a budget participant with {participant.FirstName}, {participant.LastName}, {participant.Email} in account {participant.AccountName}");

        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);
        
        Notify(nameof(CreateParticipant), "I'm checking if an account with the name exists...");
        var account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == participant.AccountName.ToLower().Trim()).FirstOrDefault();
        if (account == null)
        {
            Notify(nameof(CreateParticipant), $"I couldn't find an account named {participant.AccountName}");
            return Failure($"{participant.AccountName} is not a valid account");
        }

        Notify(nameof(CreateParticipant), "I'm checking to see if a participant with the name or email address exists");
        var existing_participant = dal.fb_BudgetParticipants.Where(i => i.Email.ToLower().Trim() == participant.Email.ToLower().Trim()
        || (i.FirstName.ToLower().Trim() == participant.FirstName.ToLower().Trim()
            && i.LastName.ToLower().Trim() == participant.LastName.ToLower().Trim())).FirstOrDefault();
        if (existing_participant != null)
        {
            Notify(nameof(CreateParticipant), $"I found a participant with matching Email {participant.Email} or name {participant.FirstName} {participant.LastName} ");
            return Failure($"Email {participant.Email} or name {participant.FirstName} {participant.LastName} is already in use.");
        }

        NotifyHost(nameof(CreateParticipant).GuidValue, "Saving participant...");
        var new_participant = new Table_fb_BudgetParticipant
        {
            AccountID = account.AccountID,
            CreateDate = DateTimeOffset.UtcNow,
            Email = participant.Email,
            ParticipantID = Guid.NewGuid(),
            Passcode = "",
            FirstName = participant.FirstName,
            LastName = participant.LastName,
            YearlyBudget = 0,
        };
        dal.fb_BudgetParticipants.Add(new_participant);
        dal.SaveChanges();

        NotifyHost(nameof(CreateParticipant).GuidValue, "Participant created");
        return Success("",true);
    }

    
    /// <summary>
    /// Updates the budget of a given participant
    /// </summary>
    /// <param name="participant_change"></param>
    /// <returns></returns>
    [Skill("Call when you need to set a user or budget participant's budget", ParameterType = typeof(ParticipantUpdateInfo))]
    public SkillResponse UpdateParticipantBudget(ParticipantUpdateInfo participant_change)
    {
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

        NotifyHost(nameof(UpdateParticipantBudget).GuidValue, $"I'll try updating the budget of {participant_change.FullName} to {participant_change.Amount}");

        Notify(nameof(UpdateParticipantBudget), $"I'm finding the participant called {participant_change.FullName}");
        Table_fb_BudgetParticipant existing_participant = null;
        if (participant_change.LastName.IsNull)
        {
            var existing_participants = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == participant_change.FirstName.ToLower().Trim()).ToList();
            if (existing_participants.Count == 1)
            {
                existing_participant = existing_participants.FirstOrDefault();
            }
            else if(existing_participants.Count > 1)
            {
                Notify(nameof(UpdateParticipantBudget), $"Multiple participants identified with the name {participant_change.FullName}");
                return Failure($"{participant_change.FullName} identifies more that one person, give last name to help narrow it down to who you want to update budget for?");
            }
        }
        else
        {
            existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == participant_change.FirstName.ToLower().Trim()
                                                                            && i.LastName.ToLower().Trim() == participant_change.LastName.ToLower().Trim()).FirstOrDefault();
        }

        if (existing_participant == null)
        {
            Notify(nameof(UpdateParticipantBudget), $"I could not find a participant with the name {participant_change.FullName}");
            return Failure($"{participant_change.FullName} is not a budget participant");
        }

        if (double.TryParse(participant_change.Amount, out double amount))
        {
            existing_participant.YearlyBudget = amount;
            dal.SaveChanges();
        }
        else
        {
            Notify(nameof(UpdateParticipantBudget), $"Invalid amount {participant_change.Amount}");
            return Failure($"The amount specified ({participant_change.Amount}) is not valid");
        }

        NotifyHost(nameof(UpdateParticipantBudget).GuidValue, "budget updated");
        return Success("",true);
    }


    [Skill("Call when you need to get the details of a budget participant given their participant id")]
    async public Task<SkillResponse> GetBudgetParticipantDetail([Parameter("The participant id of the expense")] string participant_id)
    {
        NotifyHost(nameof(GetBudgetParticipantDetail).GuidValue, $"I'm getting details for {participant_id}");
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

        var id = Guid.Parse(participant_id);
        var item = dal.fb_BudgetParticipants.Where(i => i.ParticipantID == id).FirstOrDefault();
        if (item != null)
        {
            NotifyHost(nameof(GetBudgetParticipantDetail).GuidValue, $"Serialized and sent back {item.ParticipantID} entries");
            return new SkillResponse(item, true);
        }
        else
        {
            NotifyHost(nameof(GetBudgetParticipantDetail).GuidValue, $"I could not find participant {participant_id}");
        }

        return Failure("");
    }

    [Skill("Call when you need to get a list of budget participants or users")]
    async public Task<SkillResponse> ListBudgetParticipants([Parameter("The account name used to filter the participants by.  This value must be provided")] string account_name)
    {
        try
        {
            NotifyHost(nameof(ListBudgetParticipants).GuidValue, $"I'm listing all accounts");
            FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

            NotifyHost(nameof(ListBudgetParticipants).GuidValue, "I'm checking if an account with the name exists...");
            var account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == account_name.ToLower().Trim()).FirstOrDefault();
            if (account == null)
            {
                NotifyHost(nameof(ListBudgetParticipants).GuidValue, $"I couldn't find an account named {account_name}");
                return Failure($"{account_name} is not a valid account");
            }

            var participants = dal.fb_BudgetParticipants.Where(i => i.AccountID == account.AccountID).ToList();
            return new SkillResponse(participants, true);
        }
        catch (Exception ex)
        {
        }
        return Failure("");
    }
}



public class ParticipantInfo : SkillParameters
{
    [Parameter("The account name of the budget account the participant is to be associated with.  This must be provided")]
    public string AccountName { get; set; }

    [Parameter("The first name of the participant. At least one of first or last name value must be provided")]
    public string FirstName { get; set; }

    [Parameter("The last name of the participant. At least one of first or last name value must be provided")]
    public string LastName { get; set; }

    [Parameter("The email address of the participant. This value must be provided")]
    public string Email { get; set; }

}


