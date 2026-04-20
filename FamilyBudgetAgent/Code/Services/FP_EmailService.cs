using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Net.Mail;
using System.Text;

namespace FamilyBudgetAgent;

[AIJob("Receive Email Triggered Message", TriggerCode.Http, "/events/email")]
internal class FP_EmailService : TriggeredWorker
{
    //todo: add triggered worker for receiving email messages
    async public override Task<bool> ExecuteAsync()
    {
        try
        {
            NotifyHost("I'm getting some information from email");
            var message = await TriggerContext.ReadRequestAsync<EmailAPIMessage>();
            NotifyHost($"Received message from {message.SenderEmail}");

            if (message != null)
            {
                FamilyBudgetDataContext dal = new FamilyBudgetDataContext(FBSolutionHost.ConnectionString);
                var existing_participant = dal.fb_BudgetParticipants.Where(i => i.Email.ToLower().Trim() == message.SenderEmail.ToLower().Trim()).FirstOrDefault();
                if (existing_participant == null)
                {
                    var error_email_message = await Intelligence.ProcessUserMessageAsync<DraftEmailMessage>($$"""
                    Construct a friendly email to a customer that does the following:
                    1. Introduce yourself as Family Budget Agent, the resource that will be helping the through the process
                    2. Restate your understanding of why they reached out based on this message {{message.MessageBody}}
                    3. let them know that you are unable to find the user they are emailing form in the system

                    Respond with a json document in the format:
                    {
                       "subject": //the subject of the message,
                       "message": //the email message itself in html format use the text here to populate it: 
                    }
                    """);
                    await SendEmailMessage(message.SenderEmail, error_email_message.Subject, error_email_message.Message);

                    TriggerContext.Context.Response.StatusCode = 200;
                    await TriggerContext.Context.Response.WriteAsJsonAsync(new
                    {
                        Status = "succeeded",
                    });
                }


                var route_response = await Intelligence.ProcessUserMessageAsync<AIMessage>($"Message from {existing_participant.FirstName} {existing_participant.LastName}: \"{message.MessageBody}\"");


                var success_email_message = await Intelligence.ProcessUserMessageAsync<DraftEmailMessage>($$"""
                    Construct a friendly email to a customer that does the following:
                    1. Introduce yourself as Family Budget Agent, the resource that will be helping the through the process
                    2. Restate your understanding of why they reached out based on this message {{message.MessageBody}}
                    3. Tell them the following: {{route_response.Message}}

                    Respond with a json document in the format:
                    {
                       "subject": //the subject of the message,
                       "message": //the email message itself in html format use the text here to populate it: 
                    }
                    """);
                await SendEmailMessage(message.SenderEmail, success_email_message.Subject, success_email_message.Message);

                TriggerContext.Context.Response.StatusCode = 200;
                await TriggerContext.Context.Response.WriteAsJsonAsync(new
                {
                    Status = "succeeded",
                });
                return true;
            }
        }
        catch (Exception ex)
        {
            
        }
        return false;
    }


    async Task SendEmailMessage(string email_address, string subject, string message)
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
            NotifyHost($"Cant send email to {email_address} because {ex.Message}.  Try doing this manually");
        }

    }
}
