//Mandatory namespaces
//using Microsoft.Extensions.Logging;
//using Zaria.AI.Chat;
//using Zaria.Core;

namespace FamilyBudgetAgent;

[AIJob("Healthcheck on plugin", TriggerCode.Http, "/events/ping")]
public class PingService : TriggeredWorker
{
    async public override Task<bool> ExecuteAsync()
    {
        var message = await TriggerContext.ReadRequestAsync<PingRequest>();
        NotifyHost($"This is a message from ping: {message.Data}");

        await TriggerContext.WriteResponseAsync($"{FBSolutionHost.ProductName} v{FBSolutionHost.ProductVersion} - Ping Acknowledged: {message.Data}");

        return true;
    }
}





