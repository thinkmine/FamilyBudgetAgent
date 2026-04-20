using Microsoft.Extensions.Logging;

namespace FamilyBudgetAgent;

internal class IncomeSourceAgent : LocalAIAgent
{

    [Skill("Call when you need to create a new income source")]
    public async Task<SkillResponse> CreateIncomeSource(
        [Parameter("The name of the income source.  This must be provided")]
        string income_source_name,
        [Parameter("The participant first name who this income source applies to.  This must be provided")]
        string participant_first_name,
        [Parameter("The participant last name who this income source applies to.  This must be provided")]
        string participant_last_name)
    {
        try
        {
            FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

            NotifyHost(nameof(CreateIncomeSource).GuidValue, $"Starting creating {income_source_name} for {participant_first_name} {participant_last_name}");

            if (income_source_name.IsNull)
            {
                return Success(new
                {
                    Message = "I need a name to create one",
                });
            }

            NotifyHost(nameof(CreateIncomeSource).GuidValue, $"I'm finding the participant called {participant_first_name} {participant_last_name}");

            var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == participant_first_name.ToLower().Trim()
                                                                                && i.LastName.ToLower().Trim() == participant_last_name.ToLower().Trim()).FirstOrDefault();

            if (existing_participant == null)
            {
                NotifyHost(nameof(CreateIncomeSource).GuidValue, $"I could not find a participant with the name {participant_first_name} {participant_last_name}");
                return Failure($"{participant_first_name} {participant_last_name} is not a budget participant");
            }

            NotifyHost(nameof(CreateIncomeSource).GuidValue, "Saving income source...");
            var new_income_source = new Table_fb_IncomeSource
            {
                AccountID = existing_participant.AccountID,
                CreateDate = DateTimeOffset.UtcNow,
                Name = income_source_name,
                ParticipantID = existing_participant.ParticipantID,
                IncomeSourceID = Guid.NewGuid(),
                Description = "",
            };
            dal.fb_IncomeSources.Add(new_income_source);
            dal.SaveChanges();


            return Success("", true);
        }
        catch (Exception ex)
        {
            AgentLogger.LogError(ex, $"{ex.Message}");
            NotifyHost(nameof(CreateIncomeSource).GuidValue, ex.Message);
            return Failure("I wasn't able to create an income source");
        }
    }

    [Skill("Call when you need to get the details of an income source given its Income source id")]
    async public Task<SkillResponse> GetIncomeSourceDetail([Parameter("The income source id of the income source")] string income_source_id)
    {
        NotifyHost(nameof(GetIncomeSourceDetail).GuidValue, $"I'm getting details for {income_source_id}");
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

        var id = income_source_id.GuidValue;
        var item = dal.fb_IncomeSources.Where(i => i.IncomeSourceID == id).FirstOrDefault();
        if (item != null)
        {
            NotifyHost(nameof(GetIncomeSourceDetail).GuidValue, $"Serialized and sent back {item.IncomeSourceID} entries");
            return new SkillResponse(item, true);
        }
        else
        {
            NotifyHost(nameof(GetIncomeSourceDetail).GuidValue, $"I could not find income source {income_source_id}");
        }

        return Failure("");
    }


    [Skill("Call when you need to get a list of income sources for a given account")]
    async public Task<SkillResponse> ListIncomeSources([Parameter("The account name used to filter the income sources by.  This value must be provided")] string account_name)
    {
        try
        {
            NotifyHost(nameof(ListIncomeSources).GuidValue, $"I'm listing all income sources");
            FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

            NotifyHost(nameof(ListIncomeSources).GuidValue, "I'm checking if an account with the name exists...");
            var account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == account_name.ToLower().Trim()).FirstOrDefault();
            if (account == null)
            {
                NotifyHost(nameof(ListIncomeSources).GuidValue, $"I couldn't find an account named {account_name}");
                return Failure($"{account_name} is not a valid account");
            }

            var income_sources = dal.fb_IncomeSources.Where(i => i.AccountID == account.AccountID).ToList();
            var sources = income_sources.Select(i => new
            {
                i.IncomeSourceID,
                i.Name,
                i.CreateDate,
            }).ToList();
            return new SkillResponse(sources, true);
        }
        catch (Exception ex)
        {
        }
        return Failure("");
    }
}

