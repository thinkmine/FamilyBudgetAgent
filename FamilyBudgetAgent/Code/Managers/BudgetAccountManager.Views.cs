using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal partial class BudgetAccountManager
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
                        new ColumnView("AccountName","text","Account Mame"),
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
            ID = $"form-edit-{ActivityName}",
            CanDelete = true,
            Fields =
                [
                    new FieldView("AccountName","text","Account Name"),
                    new FieldView("CreateDate","date","Create Date", true),
                ]
        });
    }
}
