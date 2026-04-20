using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal class BudgetParticipantInfo
{
    public Guid ParticipantID { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }

    public double YearlyBudgetAllowance { get; set; }

    public DateTimeOffset CreateDate { get; set; }
}
