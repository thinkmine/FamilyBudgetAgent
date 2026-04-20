using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal partial class IncomeSourceManager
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
                        new ColumnView("Name","text","Name"),
                        ColumnView.FromEntityHyperlink("ParticipantID", r => $"{r.GetFieldValue<string>("LastName")}, {r.GetFieldValue<string>("FirstName")}","Participant", "list-budgetparticipant".Plural,"form-edit-budgetparticipant"),
                        new ColumnView("Createdate","date","Create Date"),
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
                    new FieldView("Name","text","Name"),
                    new FieldView("Description","textarea","Description"),
                    new FieldView("CreateDate","date","Create Date", true),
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
                    new FieldView("Name","text","Name"),
                    new FieldView("Description","textarea","Description"),
                    new FieldView("CreateDate","date","Create Date", true),
                ]
        });
    }
}
