namespace FamilyBudgetAgent;

public static class CommunicationHelper
{
    async static internal Task SendEmailMessage(string email_address, string subject, string message, StepContext ctx)
    {
        try
        {
            var email_message = new
            {
                RecipientEmail = email_address,
                RecipientSubject = subject,
                EmailMessage = message,
            };

            var logicapp_url = "https://prod-03.northcentralus.logic.azure.com:443/workflows/7948fcd114294787b6f7e87e47740323/triggers/When_an_HTTP_request_is_received/paths/invoke?api-version=2016-10-01&sp=%2Ftriggers%2FWhen_an_HTTP_request_is_received%2Frun&sv=1.0&sig=dzmcmGyAV9oRplMnHphJVSsglJly_8N5Tkt_Vstluec";
            HttpClient client = new HttpClient();
            var response = await client.PostJsonAsync(logicapp_url, email_message);
        }
        catch (Exception ex)
        {
            ctx.NotifyHost($"Cant send email to {email_address} because {ex.Message}.  Try doing this manually");
        }

    }

    async static internal Task SendTeamsMessage(string message)
    {
        var teams_message = new
        {
            Message = message,
        };
        var logicapp_url = "https://prod-12.northcentralus.logic.azure.com:443/workflows/83216bfbf68349a5a85b0e855a3d39f2/triggers/When_an_HTTP_request_is_received/paths/invoke?api-version=2016-10-01&sp=%2Ftriggers%2FWhen_an_HTTP_request_is_received%2Frun&sv=1.0&sig=36eIK0oKx3emNT3roIJ4nJvvYT6zx6vTsJMJVh7fELY";
        HttpClient client = new HttpClient();
        var response = await client.PostJsonAsync(logicapp_url, teams_message);
    }
}
