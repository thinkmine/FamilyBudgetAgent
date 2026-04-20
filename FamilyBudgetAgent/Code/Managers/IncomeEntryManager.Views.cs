using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal partial class IncomeEntryManager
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
                        ColumnView.FromEntityHyperlink("ParticipantID", r => $"{r.GetFieldValue<string>("LastName")}, {r.GetFieldValue<string>("FirstName")}","Participant", "list-budgetparticipant".Plural,"form-edit-budgetparticipant"),
                        ColumnView.FromEntityHyperlink("IncomeSourceID", r => r.GetFieldValue<string>("Source"),"Source", "list-incomesource".Plural,"form-edit-incomesource"),  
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
            ID = $"form-new-{ActivityName}",
            CanDelete = true,
            Fields =
                [
                    FieldView.FromLookupList("ParticipantID","Participant","list-budgetparticipant".Plural,"form-edit-budgetparticipant","default"),
                    FieldView.FromLookupList("IncomeSourceID","Source","list-incomesource".Plural,"form-edit-incomesource"),
                    new FieldView("Note","textarea","Notes"),
                    new FieldView("Category","text","Category"),
                    new FieldView("Amount","money","Amount"),
                    new FieldView("CreateDate","date","Create Date"),
                ]
        });

        this.Register(new FormViewDefinition
        {
            ManagerID = this.Definition.ManagerID,
            Title = $"Edit {GetEntityType()}".ToUpper(),
            ID = $"form-edit-{ActivityName}",
            CanDelete = true,
            Fields =
                [
                    FieldView.FromLookupList("ParticipantID","Participant","list-budgetparticipant".Plural,"form-edit-budgetparticipant","default", is_readonly:true),
                    FieldView.FromLookupList("IncomeSourceID","Source","list-incomesource".Plural,"form-edit-incomesource", is_readonly:true),
                    new FieldView("Note","textarea","Notes"),
                    new FieldView("Category","text","Category"),
                    new FieldView("Amount","money","Amount"),
                    new FieldView("CreateDate","date","Create Date", true),
                ]
        });
    }
}
