using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

/// <summary>
/// Represents an email message meant to be sent out by the system
/// </summary>
public class DraftEmailMessage
{
    public string Subject { get; set; }
    public string Message { get; set; }
}

/// <summary>
/// Represents the data that is required to perform various skills in the system.
/// This class encapsulates them all into one class but all data would not be filled
/// for any one call using this
/// </summary>
public class InquiryInfo : SkillParameters
{
}

/// <summary>
/// Represents an email message sent to the system
/// </summary>
public class EmailAPIMessage
{
    public string SenderEmail { get; set; }

    public string MessageSubject { get; set; }

    public string MessageBody { get; set; }
}

/// <summary>
/// Represents a teams mesage sent to the system
/// </summary>
public class TeamsChannelMessage
{
    public string Sender { get; set; }
    public string MessageBody { get; set; }

    public int MemberCount { get; set; }
}

/// <summary>
/// Represents message sent when the system is pinged.  This is somewhat of a healthcheck
/// </summary>
public class PingRequest
{
    public string Data { get; set; }
}

public class AIMessage
{
    public string ID { get; set; }
    public string Message { get; set; }
    public bool Continue { get; set; } = true;

}
