using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

[AIJob("Receive Teams Triggered Message", TriggerCode.Http, "/events/teams")]
internal class FP_Teamservice : TriggeredWorker
{
    //todo: add triggered worer for receiving teams messages
    public override Task<bool> ExecuteAsync()
    {
        throw new NotImplementedException();
    }
}
