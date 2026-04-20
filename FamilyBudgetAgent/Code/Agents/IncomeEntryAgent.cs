namespace FamilyBudgetAgent;

internal class IncomeEntryAgent : LocalAIAgent
{
    [Skill("Call when you need to add an income entry for a participant.  An income entry is money that has been made.", ParameterType = typeof(IncomeEntryInfo))]
    async public Task<SkillResponse> LogIncome(IncomeEntryInfo income_entry)
    {
        try
        {
            FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

            NotifyHost(nameof(LogIncome).GuidValue, $"I'll try adding {income_entry.Amount} as an expense for {income_entry.ParticipantName} in the category {income_entry.Category}");

            Table_fb_BudgetParticipant existing_participant = null;
            if (income_entry.LastName.IsNull)
            {
                var existing_participants = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == income_entry.FirstName.ToLower().Trim()).ToList();
                if (existing_participants.Count == 1)
                {
                    existing_participant = existing_participants.FirstOrDefault();
                }
                else if (existing_participants.Count > 1)
                {
                    NotifyHost(nameof(LogIncome).GuidValue, $"Multiple participants identified with the name {income_entry.ParticipantName}");
                    return Failure($"{income_entry.ParticipantName} identifies more that one person, give last name to help narrow it down to who you want to update budget for?");
                }
            }
            else
            {
                existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == income_entry.FirstName.ToLower().Trim()
                                                                                && i.LastName.ToLower().Trim() == income_entry.LastName.ToLower().Trim()).FirstOrDefault();
            }

            if (existing_participant == null)
            {
                NotifyHost(nameof(LogIncome).GuidValue, $"I could not find a participant with the name {income_entry.ParticipantName}");
                return Failure($"{income_entry.ParticipantName} is not a budget participant");
            }

            var income_source = dal.fb_IncomeSources.Where(i => i.Name.ToLower().Trim() != income_entry.IncomeSourceName.ToLower().Trim()).FirstOrDefault();
            if (income_source == null)
            {
                NotifyHost(nameof(LogIncome).GuidValue, $"I could not find am income source with the name {income_entry.IncomeSourceName}");
                return Failure($"{income_entry.IncomeSourceName} is not a budget participant");
            }

            if (double.TryParse(income_entry.Amount, out double amount))
            {
                var date = DateTimeOffset.UtcNow;
                if (income_entry.ReceiptDate.IsNotNull)
                {
                    try
                    {
                        date = DateTimeOffset.Parse(income_entry.ReceiptDate);
                    }
                    catch (Exception ex)
                    {
                    }
                }

                Table_fb_IncomeEntry income = new Table_fb_IncomeEntry
                {
                    IncomeID = Guid.NewGuid(),
                    AccountID = existing_participant.AccountID,
                    Amount = amount,
                    Category = income_entry.Category,
                    CreateDate = date,
                    ParticipantID = existing_participant.ParticipantID,
                    Note = income_entry.Note,
                    IncomeSourceID = income_source.IncomeSourceID,
                };
                dal.fb_IncomeEntries.Add(income);
                dal.SaveChanges();
                return Success($"{income.IncomeID}",true);
            }
            else
            {
                NotifyHost(nameof(LogIncome).GuidValue, $"Invalid amount {income_entry.Amount}");
                return Failure($"The amount specified ({income_entry.Amount}) is not valid");
            }

        }
        catch (Exception ex)
        {
            NotifyHost(nameof(LogIncome).GuidValue, $"Error: {ex.Message}");
            return Failure("I cant do this right now");
        }
    }


    [Skill("Call when you need to get the details of an income entry given its Income id")]
    async public Task<SkillResponse> GetIncomeEntryDetail([Parameter("The income id of the income entry")] string income_id)
    {
        NotifyHost(nameof(GetIncomeEntryDetail).GuidValue, $"I'm getting details for {income_id}");
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

        var id = income_id.GuidValue;
        var item = dal.fb_IncomeEntries.Where(i => i.IncomeID == id).FirstOrDefault();
        if (item != null)
        {
            NotifyHost(nameof(GetIncomeEntryDetail).GuidValue, $"Serialized and sent back {item.ParticipantID} entries");
            return new SkillResponse(item, true);
        }
        else
        {
            NotifyHost(nameof(GetIncomeEntryDetail).GuidValue, $"I could not find income entry {income_id}");
        }

        return Failure("");
    }


    /// <summary>
    /// Lists expenses based on various criteria
    /// </summary>
    /// <param name="income_filter"></param>
    /// <returns></returns>
    [Skill("Call when you need to get a list of incomes", ParameterType = typeof(IncomeFilter))]
    async public Task<SkillResponse> ListIncomeEntries(IncomeFilter income_filter)
    {
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);


        NotifyHost(nameof(ListIncomeEntries).GuidValue, $"I'll try to return all income from {income_filter.StartDate} to {income_filter.EndDate} for {income_filter.ParticipantName}");
        DateTimeOffset start_date, end_date;
        IQueryable<Table_fb_IncomeEntry> income_entries = dal.fb_IncomeEntries;
        NotifyHost(nameof(ListIncomeEntries).GuidValue, $"Total entries {income_entries.Count()}");

        bool participants_filtered = false;

        Table_fb_BudgetAccount account = null;
        if (income_filter.AccountName.IsNotNull)
        {
            NotifyHost(nameof(ListIncomeEntries).GuidValue, $"Finding account {income_filter.AccountName}");
            account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == income_filter.AccountName.ToLower().Trim()).FirstOrDefault();
            if (account == null)
            {
                NotifyHost(nameof(ListIncomeEntries).GuidValue, $"I couldn't find an account named {income_filter.AccountName}");
                return Failure($"{income_filter.AccountName} is not a valid account");
            }
        }
        else
        {
            //see if i can get the account from the participant information
            if (income_filter.ParticipantName.IsNotNull)
            {
                NotifyHost(nameof(ListIncomeEntries).GuidValue, $"I'm filtering expenses for {income_filter.ParticipantName}");
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == income_filter.FirstName.ToLower().Trim()
                                                                                    && i.LastName.ToLower().Trim() == income_filter.LastName.ToLower().Trim()).FirstOrDefault();
                if (existing_participant != null)
                {
                    NotifyHost(nameof(ListIncomeEntries).GuidValue, $"I found an existing participant with id {existing_participant.ParticipantID}");
                    participants_filtered = true;
                    account = dal.fb_BudgetAccounts.Where(i => i.AccountID == existing_participant.AccountID).FirstOrDefault();
                    income_entries = income_entries.Where(i => i.ParticipantID == existing_participant.ParticipantID && i.AccountID == existing_participant.AccountID);
                }
                else
                {
                    NotifyHost(nameof(ListIncomeEntries).GuidValue, $"There is no participant named {income_filter.ParticipantName}");
                    return Failure("");
                }
            }
            else
            {
                NotifyHost(nameof(ListIncomeEntries).GuidValue, $"There is no account or participant information to use");
                return Failure("");
            }
        }

        if (income_filter.StartDate.IsNotNull)
        {
            NotifyHost(nameof(ListIncomeEntries).GuidValue, $"The start date to filter is {income_filter.StartDate}");
            start_date = DateTimeOffset.Parse(income_filter.StartDate);
            income_entries = income_entries.Where(i => i.CreateDate >= start_date);
        }

        if (income_filter.EndDate.IsNotNull)
        {
            NotifyHost(nameof(ListIncomeEntries).GuidValue, $"The end date to filter is {income_filter.EndDate}");
            end_date = DateTimeOffset.Parse(income_filter.EndDate);
            income_entries = income_entries.Where(i => i.CreateDate <= end_date);
        }


        if (income_filter.Category.IsNotNull)
        {
            NotifyHost(nameof(ListIncomeEntries).GuidValue, $"The category to filter is {income_filter.Category}");
            income_entries = income_entries.Where(i => i.Category == income_filter.Category);
        }

        //filter based on the participant name if it has not already been filtered
        if (participants_filtered == false)
        {
            NotifyHost(nameof(ListIncomeEntries).GuidValue, $"Checking if I should filter based on participant");
            if (income_filter.ParticipantName.IsNotNull)
            {
                NotifyHost(nameof(ListIncomeEntries).GuidValue, $"I'm filtering for {income_filter.ParticipantName}");
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == income_filter.FirstName.ToLower().Trim()
                                                                                    && i.LastName.ToLower().Trim() == income_filter.LastName.ToLower().Trim()).FirstOrDefault();
                if (existing_participant != null)
                {
                    NotifyHost(nameof(ListIncomeEntries).GuidValue, $"I filtered for participant id {existing_participant.ParticipantID}");
                    income_entries = income_entries.Where(i => i.ParticipantID == existing_participant.ParticipantID);
                }
            }
            else
            {
                NotifyHost(nameof(ListIncomeEntries).GuidValue, $"No participant filtering required");
            }
        }

        var retval = income_entries.Select(i => new
        {
            i.IncomeID,
            i.Category,
            i.Amount,
            i.CreateDate,
        }).ToList();
        if (retval.Count() > 0)
        {
            NotifyHost(nameof(ListIncomeEntries).GuidValue, $"serialized and sent back {retval.Count} entries");
            return new SkillResponse(retval, true);
        }


        return Failure("");
    }


    /// <summary>
    /// Lists expenses based on various criteria
    /// </summary>
    /// <param name="income_filter"></param>
    /// <returns></returns>
    [Skill("Call when you need to get a list of incomes", ParameterType = typeof(IncomeFilter))]
    async public Task<SkillResponse> IncomeEntriesSum(IncomeFilter income_filter)
    {
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);


        NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"I'll try to return all income from {income_filter.StartDate} to {income_filter.EndDate} for {income_filter.ParticipantName}");
        DateTimeOffset start_date, end_date;
        IQueryable<Table_fb_IncomeEntry> income_entries = dal.fb_IncomeEntries;
        NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"Total entries {income_entries.Count()}");

        bool participants_filtered = false;

        Table_fb_BudgetAccount account = null;
        if (income_filter.AccountName.IsNotNull)
        {
            NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"Finding account {income_filter.AccountName}");
            account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == income_filter.AccountName.ToLower().Trim()).FirstOrDefault();
            if (account == null)
            {
                NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"I couldn't find an account named {income_filter.AccountName}");
                return Failure($"{income_filter.AccountName} is not a valid account");
            }
        }
        else
        {
            //see if i can get the account from the participant information
            if (income_filter.ParticipantName.IsNotNull)
            {
                NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"I'm filtering expenses for {income_filter.ParticipantName}");
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == income_filter.FirstName.ToLower().Trim()
                                                                                    && i.LastName.ToLower().Trim() == income_filter.LastName.ToLower().Trim()).FirstOrDefault();
                if (existing_participant != null)
                {
                    NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"I found an existing participant with id {existing_participant.ParticipantID}");
                    participants_filtered = true;
                    account = dal.fb_BudgetAccounts.Where(i => i.AccountID == existing_participant.AccountID).FirstOrDefault();
                    income_entries = income_entries.Where(i => i.ParticipantID == existing_participant.ParticipantID && i.AccountID == existing_participant.AccountID);
                }
                else
                {
                    NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"There is no participant named {income_filter.ParticipantName}");
                    return Failure("");
                }
            }
            else
            {
                NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"There is no account or participant information to use");
                return Failure("");
            }
        }

        if (income_filter.StartDate.IsNotNull)
        {
            NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"The start date to filter is {income_filter.StartDate}");
            start_date = DateTimeOffset.Parse(income_filter.StartDate);
            income_entries = income_entries.Where(i => i.CreateDate >= start_date);
        }

        if (income_filter.EndDate.IsNotNull)
        {
            NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"The end date to filter is {income_filter.EndDate}");
            end_date = DateTimeOffset.Parse(income_filter.EndDate);
            income_entries = income_entries.Where(i => i.CreateDate <= end_date);
        }


        if (income_filter.Category.IsNotNull)
        {
            NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"The category to filter is {income_filter.Category}");
            income_entries = income_entries.Where(i => i.Category == income_filter.Category);
        }

        //filter based on the participant name if it has not already been filtered
        if (participants_filtered == false)
        {
            NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"Checking if I should filter based on participant");
            if (income_filter.ParticipantName.IsNotNull)
            {
                NotifyHost(nameof(ListIncomeEntries).GuidValue, $"I'm filtering for {income_filter.ParticipantName}");
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == income_filter.FirstName.ToLower().Trim()
                                                                                    && i.LastName.ToLower().Trim() == income_filter.LastName.ToLower().Trim()).FirstOrDefault();
                if (existing_participant != null)
                {
                    NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"I filtered for participant id {existing_participant.ParticipantID}");
                    income_entries = income_entries.Where(i => i.ParticipantID == existing_participant.ParticipantID);
                }
            }
            else
            {
                NotifyHost(nameof(IncomeEntriesSum).GuidValue, $"No participant filtering required");
            }
        }

        var sum = income_entries.Sum(i => i.Amount);
        return new SkillResponse(sum, true);

    }
}
