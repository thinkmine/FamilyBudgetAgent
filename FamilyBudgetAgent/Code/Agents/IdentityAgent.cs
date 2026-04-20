using Azure.Storage.Blobs.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal class IdentityAgent : LocalAIAgent
{
    [Skill("Call when you need to resolve the name of the interacting user based on an alias like 'I','Me','My'")]
    public SkillResponse GetUserName(
        [Parameter("The alias of the interacting user, for example 'I','Me','My'")]string alias)
    {
        NotifyHost(nameof(GetUserName).GuidValue, $"Identifying alias {alias}");

        NotifyHost(nameof(GetUserName).GuidValue, $"memory_count: {Memory.Count}");

        

        if (Memory.ContainsKey("userid"))
        {
            string email = Memory.Get<string>("userid");
            NotifyHost(nameof(GetUserName).GuidValue, $"I understand that {alias} is {email}");
            FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);
            var participant = dal.fb_BudgetParticipants.Where(i => i.Email.ToLower().Trim() == email.ToLower().Trim()).FirstOrDefault();
            if (participant != null)
            {
                NotifyHost(nameof(GetUserName).GuidValue, $"I now know {alias} is {participant.FirstName} {participant.LastName}");
                return Success($"{participant.FirstName} {participant.LastName}", true);
            }
        }
        NotifyHost(nameof(GetUserName).GuidValue, $"I can't find you");
        return Failure("I can't resolve that alias");
    }
}
