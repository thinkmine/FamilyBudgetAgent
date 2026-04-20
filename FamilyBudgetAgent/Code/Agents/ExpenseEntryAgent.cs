using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

/**
 * Get the list of expense entries sorted by some criteria (search)
 * Get an expense entry (or get details about it)
 * Create an expense entry
 * Get average
 * Get high
 * Get low
 * Get grouped by criteria like category
 * Calculate Sum
 **/
internal class ExpenseEntryAgent : LocalAIAgent
{
    /// <summary>
    /// Logs the expense
    /// </summary>
    /// <param name="participant_change"></param>
    /// <returns></returns>
    [Skill("Call when you need to add an expense entry for a participant", ParameterType = typeof(ExpenseEntryInfo))]
    async public Task<SkillResponse> LogExpense(ExpenseEntryInfo participant_change)
    {
        try
        {
            FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

            NotifyHost(nameof(LogExpense).GuidValue, $"I'll try adding {participant_change.Amount} as an expense for {participant_change.ParticipantName} in the category {participant_change.Category}");

            Table_fb_BudgetParticipant existing_participant = null;
            if (participant_change.LastName.IsNull)
            {
                var existing_participants = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == participant_change.FirstName.ToLower().Trim()).ToList();
                if (existing_participants.Count == 1)
                {
                    existing_participant = existing_participants.FirstOrDefault();
                }
                else if (existing_participants.Count > 1)
                {
                    NotifyHost(nameof(LogExpense).GuidValue, $"Multiple participants identified with the name {participant_change.ParticipantName}");
                    return Failure($"{participant_change.ParticipantName} identifies more that one person, give last name to help narrow it down to who you want to update budget for?");
                }
            }
            else
            {
                existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == participant_change.FirstName.ToLower().Trim()
                                                                                && i.LastName.ToLower().Trim() == participant_change.LastName.ToLower().Trim()).FirstOrDefault();
            }

            if (existing_participant == null)
            {
                NotifyHost(nameof(LogExpense).GuidValue, $"I could not find a participant with the name {participant_change.ParticipantName}");
                return Failure($"{participant_change.ParticipantName} is not a budget participant");
            }

            if (double.TryParse(participant_change.Amount, out double amount))
            {
                var date = DateTimeOffset.UtcNow;
                if (participant_change.ExpenseDate.IsNotNull)
                {
                    try
                    {
                        date = DateTimeOffset.Parse(participant_change.ExpenseDate);
                    }
                    catch (Exception ex)
                    {

                    }
                }
                Table_fb_ExpenseEntry expense = new Table_fb_ExpenseEntry
                {
                    EntryID = Guid.NewGuid(),
                    AccountID = existing_participant.AccountID,
                    Amount = amount,
                    Category = participant_change.Category,
                    CreateDate = date,
                    ParticipantID = existing_participant.ParticipantID,
                    Exclude = false,
                    Reason = participant_change.Reason,

                };
                dal.fb_ExpenseEntries.Add(expense);
                dal.SaveChanges();
                return Success($"{expense.EntryID}",true);
            }
            else
            {
                NotifyHost(nameof(LogExpense).GuidValue, $"Invalid amount {participant_change.Amount}");
                return Failure($"The amount specified ({participant_change.Amount}) is not valid");
            }


        }
        catch (Exception ex)
        {
            NotifyHost(nameof(LogExpense).GuidValue, $"Error: {ex.Message}");
            return Failure("I cant do this right now");
        }
    }


    /// <summary>
    /// Adds a not the the expense
    /// </summary>
    /// <param name="expense_id"></param>
    /// <param name="note"></param>
    /// <returns></returns>
    [Skill("Call when you need to add a note to an expense")]
    public SkillResponse AddExpenseNote(
        [Parameter("Identifier of the expense")] string expense_id,
        [Parameter("A note associated with an given expense entry")] string note)
    {
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

        NotifyHost(nameof(AddExpenseNote).GuidValue, $"I'll try adding a note to expense {expense_id}");
        var id = Guid.Parse(expense_id);
        var expense = dal.fb_ExpenseEntries.Where(i => i.EntryID == id).FirstOrDefault();
        if (expense == null)
        {
            NotifyHost(nameof(AddExpenseNote).GuidValue, $"I couldn't find the expense entry");
            return Failure($"I couldn't find the expense with id {expense_id}");
        }

        expense.Notes = $"{expense.Notes}\n{note}".Trim();
        dal.SaveChanges();

        NotifyHost(nameof(AddExpenseNote).GuidValue, "Note added to the expense");
        return Success("",true);
    }


    /// <summary>
    /// Lists expenses based on various criteria
    /// </summary>
    /// <param name="expenses_filter"></param>
    /// <returns></returns>
    [Skill("Call when you need to get a list of expenses", ParameterType = typeof(ExpensesFilter))]
    async public Task<SkillResponse> ListExpenses(ExpensesFilter expenses_filter)
    {
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);


        NotifyHost(nameof(ListExpenses).GuidValue, $"I'll try to return all expenses from {expenses_filter.StartDate} to {expenses_filter.EndDate} for {expenses_filter.ParticipantName}");
        DateTimeOffset start_date, end_date;
        IQueryable<Table_fb_ExpenseEntry> expense_entries = dal.fb_ExpenseEntries;
        NotifyHost(nameof(ListExpenses).GuidValue, $"Total entries {expense_entries.Count()}");

        bool participants_filtered = false;

        Table_fb_BudgetAccount account = null;
        if (expenses_filter.AccountName.IsNotNull)
        {
            NotifyHost(nameof(ListExpenses).GuidValue, $"Finding account {expenses_filter.AccountName}");
            account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == expenses_filter.AccountName.ToLower().Trim()).FirstOrDefault();
            if (account == null)
            {
                NotifyHost(nameof(ListExpenses).GuidValue, $"I couldn't find an account named {expenses_filter.AccountName}");
                return Failure($"{expenses_filter.AccountName} is not a valid account");
            }
        }
        else
        {
            //see if i can get the account from the participant information
            if (expenses_filter.ParticipantName.IsNotNull)
            {
                NotifyHost(nameof(ListExpenses).GuidValue, $"I'm filtering expenses for {expenses_filter.ParticipantName}");
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == expenses_filter.FirstName.ToLower().Trim()
                                                                                    && i.LastName.ToLower().Trim() == expenses_filter.LastName.ToLower().Trim()).FirstOrDefault();
                if (existing_participant != null)
                {
                    NotifyHost(nameof(ListExpenses).GuidValue, $"I found an existing participant with id {existing_participant.ParticipantID}");
                    participants_filtered = true;
                    account = dal.fb_BudgetAccounts.Where(i => i.AccountID == existing_participant.AccountID).FirstOrDefault();
                    expense_entries = expense_entries.Where(i => i.ParticipantID == existing_participant.ParticipantID && i.AccountID == existing_participant.AccountID);
                }
                else
                {
                    NotifyHost(nameof(ListExpenses).GuidValue, $"There is no participant named {expenses_filter.ParticipantName}");
                    return Failure("");
                }
            }
            else
            {
                NotifyHost(nameof(ListExpenses).GuidValue, $"There is no account or participant information to use");
                return Failure("");
            }
        }

        if (expenses_filter.StartDate.IsNotNull)
        {
            NotifyHost(nameof(ListExpenses).GuidValue, $"The start date to filter is {expenses_filter.StartDate}");
            start_date = DateTimeOffset.Parse(expenses_filter.StartDate);
            expense_entries = expense_entries.Where(i => i.CreateDate >= start_date);
        }

        if (expenses_filter.EndDate.IsNotNull)
        {
            NotifyHost(nameof(ListExpenses).GuidValue, $"The end date to filter is {expenses_filter.EndDate}");
            end_date = DateTimeOffset.Parse(expenses_filter.EndDate);
            expense_entries = expense_entries.Where(i => i.CreateDate <= end_date);
        }


        if (expenses_filter.Category.IsNotNull)
        {
            NotifyHost(nameof(ListExpenses).GuidValue, $"The category to filter is {expenses_filter.Category}");
            expense_entries = expense_entries.Where(i => i.Category == expenses_filter.Category);
        }

        //filter based on the participant name if it has not already been filtered
        if (participants_filtered == false)
        {
            NotifyHost(nameof(ListExpenses).GuidValue, $"Checking if I should filter based on participant");
            if (expenses_filter.ParticipantName.IsNotNull)
            {
                NotifyHost(nameof(ListExpenses).GuidValue, $"I'm filtering for {expenses_filter.ParticipantName}");
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == expenses_filter.FirstName.ToLower().Trim()
                                                                                    && i.LastName.ToLower().Trim() == expenses_filter.LastName.ToLower().Trim()).FirstOrDefault();
                if (existing_participant != null)
                {
                    NotifyHost(nameof(ListExpenses).GuidValue, $"I filtered for participant id {existing_participant.ParticipantID}");
                    expense_entries = expense_entries.Where(i => i.ParticipantID == existing_participant.ParticipantID);
                }
            }
            else
            {
                NotifyHost(nameof(ListExpenses).GuidValue, $"No participant filtering required");
            }
        }

        var retval = expense_entries.Select(i => new
        {
            i.EntryID,
            i.Reason,
            i.Category,
            i.Amount,
            i.CreateDate,
        }).ToList();
        if (retval.Count() > 0)
        {
            NotifyHost(nameof(ListExpenses).GuidValue, $"serialized and sent back {retval.Count} entries");
            return new SkillResponse(retval, true);
        }


        return Failure("");
    }

    /// <summary>
    /// Lists expenses based on various criteria
    /// </summary>
    /// <param name="expenses_filter"></param>
    /// <returns></returns>
    [Skill("Call when you need to get a sum of expenses spent during a time period", ParameterType = typeof(ExpensesFilter))]
    async public Task<SkillResponse> ExpenseEntriesSum(ExpensesFilter expenses_filter)
    {
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);


        NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"I'll try to return all expenses from {expenses_filter.StartDate} to {expenses_filter.EndDate} for {expenses_filter.ParticipantName}");
        DateTimeOffset start_date, end_date;
        IQueryable<Table_fb_ExpenseEntry> expense_entries = dal.fb_ExpenseEntries;
        NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"Total entries {expense_entries.Count()}");

        bool participants_filtered = false;

        Table_fb_BudgetAccount account = null;
        if (expenses_filter.AccountName.IsNotNull)
        {
            NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"Finding account {expenses_filter.AccountName}");
            account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == expenses_filter.AccountName.ToLower().Trim()).FirstOrDefault();
            if (account == null)
            {
                NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"I couldn't find an account named {expenses_filter.AccountName}");
                return Failure($"{expenses_filter.AccountName} is not a valid account");
            }
        }
        else
        {
            //see if i can get the account from the participant information
            if (expenses_filter.ParticipantName.IsNotNull)
            {
                NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"I'm filtering expenses for {expenses_filter.ParticipantName}");
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == expenses_filter.FirstName.ToLower().Trim()
                                                                                    && i.LastName.ToLower().Trim() == expenses_filter.LastName.ToLower().Trim()).FirstOrDefault();
                if (existing_participant != null)
                {
                    NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"I found an existing participant with id {existing_participant.ParticipantID}");
                    participants_filtered = true;
                    account = dal.fb_BudgetAccounts.Where(i => i.AccountID == existing_participant.AccountID).FirstOrDefault();
                    expense_entries = expense_entries.Where(i => i.ParticipantID == existing_participant.ParticipantID && i.AccountID == existing_participant.AccountID);
                }
                else
                {
                    NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"There is no participant named {expenses_filter.ParticipantName}");
                    return Failure("");
                }
            }
            else
            {
                NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"There is no account or participant information to use");
                return Failure("");
            }
        }

        if (expenses_filter.StartDate.IsNotNull)
        {
            NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"The start date to filter is {expenses_filter.StartDate}");
            start_date = DateTimeOffset.Parse(expenses_filter.StartDate);
            expense_entries = expense_entries.Where(i => i.CreateDate >= start_date);
        }

        if (expenses_filter.EndDate.IsNotNull)
        {
            NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"The end date to filter is {expenses_filter.EndDate}");
            end_date = DateTimeOffset.Parse(expenses_filter.EndDate);
            expense_entries = expense_entries.Where(i => i.CreateDate <= end_date);
        }


        if (expenses_filter.Category.IsNotNull)
        {
            NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"The category to filter is {expenses_filter.Category}");
            expense_entries = expense_entries.Where(i => i.Category == expenses_filter.Category);
        }

        //filter based on the participant name if it has not already been filtered
        if (participants_filtered == false)
        {
            NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"Checking if I should filter based on participant");
            if (expenses_filter.ParticipantName.IsNotNull)
            {
                NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"I'm filtering for {expenses_filter.ParticipantName}");
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.FirstName.ToLower().Trim() == expenses_filter.FirstName.ToLower().Trim()
                                                                                    && i.LastName.ToLower().Trim() == expenses_filter.LastName.ToLower().Trim()).FirstOrDefault();
                if (existing_participant != null)
                {
                    NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"I filtered for participant id {existing_participant.ParticipantID}");
                    expense_entries = expense_entries.Where(i => i.ParticipantID == existing_participant.ParticipantID);
                }
            }
            else
            {
                NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"No participant filtering required");
            }
        }

        var sum = expense_entries.Sum(i => i.Amount);
        NotifyHost(nameof(ExpenseEntriesSum).GuidValue, $"Serialized and sent back {sum} entries");
        return new SkillResponse(sum, true);


    }


    /// <summary>
    /// Gets the details associated with the account
    /// </summary>
    /// <param name="entry_id"></param>
    /// <returns></returns>
    [Skill("Call when you need to get the details of an expense given it's entry id")]
    async public Task<SkillResponse> GetExpenseDetail([Parameter("The entry id of the expense")] string entry_id)
    {
        NotifyHost(nameof(GetExpenseDetail).GuidValue, $"I'm getting details for {entry_id}");
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

        var id = entry_id.GuidValue;
        var entry = dal.fb_ExpenseEntries.Where(i => i.EntryID == id).FirstOrDefault();
        if (entry != null)
        {
            NotifyHost(nameof(ListExpenses).GuidValue, $"Serialized and sent back {entry.EntryID} entries");
            return new SkillResponse(entry, true);
        }
        else
        {
            NotifyHost(nameof(GetExpenseDetail).GuidValue, $"I could not find expense entry {entry_id}");
        }

        return Failure("");
    }


}
