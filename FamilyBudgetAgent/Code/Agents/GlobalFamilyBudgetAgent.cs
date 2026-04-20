using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

public class GlobalFamilyBudgetAgent : LocalAIAgent
{
    [Skill("Call when you need to know the health and status of the platform")]
    public async Task<SkillResponse> CheckSystemStatus()
    {
        try
        {
            NotifyHost(nameof(CheckSystemStatus).GuidValue, "Status check starting");

            AgentLogger.LogError("This is an error logged");
            /**
             * Check some criteria to determine if the system is functioning properly
             * For instance check 
             * 
             * */

            //is the database connected
            FamilyBudgetDataContext ctx = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);
            var count = ctx.fb_BudgetAccounts.Count();
            NotifyHost(nameof(CheckSystemStatus).GuidValue, "Database test succeeded");

            NotifyHost(nameof(CheckSystemStatus).GuidValue, "Status check ending");
            return Success(new
            {
                Message = "The system is functioning properly",
            });
        }
        catch (Exception ex)
        {
            NotifyHost(nameof(CheckSystemStatus).GuidValue, $"Unable to validate system because: {ex.Message}");
            return Success(new
            {
                Message = "System not working",
            });
        }
    }

    [
        Skill("Call when you need to know the current date")
    ]
    public SkillResponse GetCurrentDate()
    {
        NotifyHost(nameof(GetCurrentDate).GuidValue, $"***Agent: {nameof(GetCurrentDate)}***");
        return Success($"{DateTime.Now.Date}",true);
    }

    [Skill("Call when you need to know the time")]
    public SkillResponse GetCurrentTime()
    {
        NotifyHost(nameof(GetCurrentTime).GuidValue, $"***Agent: {nameof(GetCurrentTime)}***");
        return new SkillResponse($"You know that the time is {DateTime.Now.ToString()}");
    }
}

public class FamilBudgetAgent : LocalAIAgent
{
    //public bool GetAccount(string account_name, out Table_fb_BudgetAccount account)
    //{
    //    NotifyHost(nameof(CreateParticipant), "I'm checking if an account with the name exists...");
    //    var account = dal.fb_BudgetAccounts.Where(i => i.AccountName.ToLower().Trim() == participant.AccountName.ToLower().Trim()).FirstOrDefault();
    //    if (account == null)
    //    {
    //        Notify(nameof(CreateParticipant), $"I couldn't find an account named {participant.AccountName}");
    //        return Failure($"{participant.AccountName} is not a valid account");
    //    }
    //}
}
