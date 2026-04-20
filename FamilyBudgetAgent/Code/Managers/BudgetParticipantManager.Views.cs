using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal partial class BudgetParticipantManager
{
    public override void OnRegisterLists()
    {
        this.Register(new ListViewDefinition
        {
            ManagerID = this.Definition.ManagerID,
            Title = $"List {GetEntityType().Plural}".ToUpper(),
            ID = $"list-{ActivityName.Plural}",
            DetailsFormID = $"form-edit-{ActivityName}",
            NewFormID = $"form-new-{ActivityName}",
            CanDelete = true,
            CanAdd = true,
            CanCreate = true,
            CustomActions = [],
            Columns = [
                        new ColumnView("FirstName","text","First Name"),
                        new ColumnView("LastName","text","Last Name"),
                        new ColumnView("Email","text","Email"),
                        new ColumnView("YearlyBudget","money","Budget"),
                        new ColumnView("CreateDate","date","Create Date"),
                    ],
        });

    }

    public override void OnRegisterForms()
    {
        this.Register(new FormViewDefinition
        {
            ManagerID = this.Definition.ManagerID,
            Title = $"New {GetEntityType()}".ToUpper(),
            ID = $"form-new-{ActivityName}",
            CanDelete = true,
            Fields =
                [
                    FieldView.FromLookupList("AccountID","Account","list-budgetaccount".Plural,"form-edit-budgetaccount"),
                    new FieldView("FirstName","text","First Name"),
                    new FieldView("LastName","text","Last Name"),
                    new FieldView("Email","text","Email"),
                    new FieldView("Passcode","password","Passcode"),
                    new FieldView("YearlyBudget","money","Yearly Budget"),
                    new FieldView("CreateDate","date","Create Date", true),
                ]
        });

        this.Register(new FormViewDefinition
        {
            ManagerID = this.Definition.ManagerID,
            Title = $"New {GetEntityType()}".ToUpper(),
            ID = $"form-edit-{ActivityName}",
            CanDelete = true,
            Fields =
            [
                FieldView.FromLookupList("AccountID","Account","list-budgetaccount".Plural,"form-edit-budgetaccount"),
                new FieldView("FirstName","text","First Name"),
                new FieldView("LastName","text","Last Name"),
                new FieldView("Email","text","Email"),
                new FieldView("Passcode","password","Passcode"),
                new FieldView("YearlyBudget","money","Yearly Budget"),
                new FieldView("CreateDate","date","Create Date", true),
            ]
        });
    }
}
