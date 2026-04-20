namespace FamilyBudgetAgent;

public class ParticipantUpdateInfo : SkillParameters
{
    [Parameter("The first name of the participant. At least one of first or last name value must be provided")]
    public string FirstName { get; set; }

    [Parameter("The last name of the participant. At least one of first or last name value must be provided")]
    public string LastName { get; set; }

    [Parameter("The budget amount of the participant. This value must be provided")]
    public string Amount { get; set; }

    public string FullName
    {
        get
        {
            return $"{FirstName} {LastName}";
        }
    }
}


public class ExpenseEntryInfo : SkillParameters
{
    [Parameter("The first name of the participant. At least one of first or last name value must be provided")]
    public string FirstName { get; set; }

    [Parameter("The last name of the participant. At least one of first or last name value must be provided")]
    public string LastName { get; set; }

    [Parameter("The budget amount of the participant. This value must be provided")]
    public string Amount { get; set; }



    [Parameter("The reason for the expense. This value must be provided")]
    public string Reason { get; set; }

    [Parameter("The category for the expense. If a value is not provided use the reason to specify a one word cateogry")]
    public string Category { get; set; }

    [Parameter("The date of the expense.  If a value is not provided use today's date")]
    public string ExpenseDate { get; set; }

    public string ParticipantName
    {
        get
        {
            return $"{FirstName} {LastName}";
        }
    }
}

public class IncomeEntryInfo : SkillParameters
{
    [Parameter("The first name of the participant. At least one of first or last name value must be provided")]
    public string FirstName { get; set; }

    [Parameter("The last name of the participant. At least one of first or last name value must be provided")]
    public string LastName { get; set; }

    [Parameter("The budget amount of the participant. This value must be provided")]
    public string Amount { get; set; }

    [Parameter("The category for the expense. If a value is not provided use the Note value to specify a one word cateogry")]
    public string Category { get; set; }

    [Parameter("The reason for the expense.")]
    public string Note { get; set; }

    [Parameter("The name of the income source this income came from. This value must be provided")]
    public string IncomeSourceName { get; set; }

    [Parameter("The date the income was received.  If a value is not provided use today's date")]
    public string ReceiptDate { get; set; }


    public string ParticipantName
    {
        get
        {
            return $"{FirstName} {LastName}";
        }
    }
}

public class ExpensesFilter : SkillParameters
{

    [Parameter("The name of the account. This value must be provided if first and last name are not provided")]
    public string AccountName { get; set; }

    [Parameter("The name of the participant. Optional")]
    public string FirstName { get; set; }

    [Parameter("The name of the participant. Optional")]
    public string LastName { get; set; }

    [Parameter("Start date of items requested")]
    public string StartDate { get; set; } 

    [Parameter("End date of items requested")]
    public string EndDate { get; set; }

    [Parameter("The category of the expense.  Optional")]
    public string Category { get; set; }

    public string ParticipantName
    {
        get
        {
            return $"{FirstName} {LastName}";
        }
    }


}

public class IncomeFilter : SkillParameters
{

    [Parameter("The name of the account. This value must be provided if first and last name are not provided")]
    public string AccountName { get; set; }

    [Parameter("The name of the participant. Optional")]
    public string FirstName { get; set; }

    [Parameter("The name of the participant. Optional")]
    public string LastName { get; set; }

    [Parameter("Start date of items requested")]
    public string StartDate { get; set; }

    [Parameter("End date of items requested")]
    public string EndDate { get; set; }

    [Parameter("The category of the expense.  Optional")]
    public string Category { get; set; }

    public string ParticipantName
    {
        get
        {
            return $"{FirstName} {LastName}";
        }
    }


}

