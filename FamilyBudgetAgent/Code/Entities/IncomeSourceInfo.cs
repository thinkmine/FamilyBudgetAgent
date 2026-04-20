using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;

namespace FamilyBudgetAgent;

internal class IncomeSourceInfo
{
    public Guid IncomeSourceID { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public DateTimeOffset CreateDate { get; set; }
}
