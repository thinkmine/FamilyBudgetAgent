using System;
using System.Collections.Generic;
using System.Net.Http.Json;
using System.Text;

namespace FamilyBudgetAgent;

[AIJob("Family Budget Worker", TriggerCode.Time, "* 1 * * * *")]
internal class FPBackgroundWorker : TriggeredWorker
{
    /**
     * Does summary calculations and send emails out to 
     * the user based on those.  For instance (how much did you spend last week)
     * 
     * Identifies places where you should explore loyaly programs
     * 
     * Informs of events associated with the participant's budget
     * 
     */
    async public override Task<bool> ExecuteAsync()
    {
        Console.WriteLine($"{DateTime.Now}");
        return true;
    }
}
