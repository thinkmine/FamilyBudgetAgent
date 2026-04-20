using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal class BudgetAccountAgent : LocalAIAgent
{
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
    [Skill("Call when you need to create a new budget account")]
    public async Task<SkillResponse> CreateAccount(
        [Parameter("The account name of the budget account.  This must be provided")]
        string account_name)
    {
        try
        {
            NotifyHost(nameof(CreateAccount).GuidValue, $"Starting creating {account_name}");

            if (account_name.IsNull)
            {
                return Success(new
                {
                    Message = "I need an account name to create one",
                });
            }

            //is the database connected
            FamilyBudgetDataContext ctx = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);
            var new_account = new Table_fb_BudgetAccount
            {
                AccountID = Guid.NewGuid(),
                AccountName = account_name,
                CreateDate = DateTimeOffset.UtcNow,
            };
            ctx.fb_BudgetAccounts.Add(new_account);
            ctx.SaveChanges();
            return Success("", true);
        }
        catch (Exception ex)
        {
            AgentLogger.LogError(ex, $"{ex.Message}");
            NotifyHost(nameof(CreateAccount).GuidValue,ex.Message);
            return Failure("I wasn't able to create the account");
        }
    }

    [Skill("Call when you need to get the details of a budget account given its account id")]
    async public Task<SkillResponse> GetBudgetAccountDetail([Parameter("The account id of the account")] string account_id)
    {
        NotifyHost(nameof(GetBudgetAccountDetail).GuidValue, $"I'm getting details for {account_id}");
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

        var id = account_id.GuidValue;
        var item = dal.fb_BudgetAccounts.Where(i => i.AccountID == id).FirstOrDefault();
        if (item != null)
        {
            
            NotifyHost(nameof(GetBudgetAccountDetail).GuidValue, $"Serialized and sent back {item.AccountID} entries");
            return new SkillResponse(item, true);
        }
        else
        {
            NotifyHost(nameof(GetBudgetAccountDetail).GuidValue, $"I could not find budget account {account_id}");
        }

        return Failure("");
    }

    [Skill("Call when you need to update the description of the specified budget account")]
    async public Task<SkillResponse> UpudateAccountDescription(
        [Parameter("The account name of the account. Must be provided")] string account_name,
        [Parameter("The updated description of the account")] string description)
    {
        NotifyHost(nameof(GetBudgetAccountDetail).GuidValue, $"I'm getting details for {account_name}");
        FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);

        var account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == account_name.ToLower().Trim()).FirstOrDefault();
        if (account != null)
        {
            NotifyHost(nameof(GetBudgetAccountDetail).GuidValue, $"I found an account called {account_name}");
            account.Description = description;
            dal.SaveChanges();
        }

        return Failure("");
    }

    [Skill("Call when you need to get a list of budget accounts")]
    async public Task<SkillResponse> ListAccounts()
    {
        try
        {
            NotifyHost(nameof(GetBudgetAccountDetail).GuidValue, $"I'm listing all accounts");
            FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);
            return new SkillResponse(dal.fb_BudgetAccounts.ToList(), true);
        }
        catch (Exception ex)
        {
        }
        return Failure("");
    }
}
