using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal partial class ExpenseEntryManager
{
    public override void OnRegisterLists()
    {
        this.Register(new ListViewDefinition
        {
            ManagerID = this.Definition.ManagerID,
            Title = $"List {GetEntityType().Plural}".ToUpper(),
            ID = $"list-{ActivityName.Plural}",
            DetailsFormID = $"form-edit-{ActivityName}",
            CanDelete = true,
            CanAdd = true,
            CanCreate = true,
            CustomActions = [],
            Columns = [
                        ColumnView.FromEntityHyperlink("ParticipantID", r => $"{r.GetFieldValue<string>("LastName")}, {r.GetFieldValue<string>("FirstName")}","Participant", "list-budgetparticipant".Plural,"form-edit-budgetparticipant"),
                        new ColumnView("Reason","text","Reason"),
                        new ColumnView("Category","text","Category"),
                        new ColumnView("Amount","money","Amount"),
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
            ID = $"form-edit-{ActivityName}",
            CanDelete = true,
            Fields =
                [
                    FieldView.FromLookupList("AccountID","Account","list-budgetaccount".Plural,"form-edit-budgetaccount"),
                    FieldView.FromLookupList("ParticipantID","Participant","list-budgetparticipant".Plural,"form-edit-budgetparticipant","default"),
                    new FieldView("Reason","text","Reason"),
                    new FieldView("Category","text","Category"),
                    new FieldView("Amount","money","Amount"),
                    new FieldView("Exclude","bool","Exclude"),
                    new FieldView("Notes","textarea","Notes").OnPage("page_notes","All Notes"),
                   
                    new FieldView("CreateDate","date","Create Date"),
                ]
        });
    }
}
