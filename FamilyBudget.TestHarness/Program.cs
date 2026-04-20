using FamilyBudgetAgent;

namespace FamilyBudget.TestHarness
{
    internal class Program
    {
        async static Task Main(string[] args)
        {
            var host = new CalabashDevHost();
            await host.InitializeAI<FBSolutionHost>(new HostSettings
            {
                //todo: add ai endpoint data here

                LogCategory = "family_budget",
                Username = "technology@thinkmine.com",
                HttpListenPort = 5000,
                BasePath = "/api",
            });
            await host.StartREPL();
            //await host.StartHTTP();
            //await host.StartBackgroundWorker();
        }
    }
}
