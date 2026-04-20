using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal partial class BudgetAccountManager : ActivityManager
{
    public override DataRecord OnNew(string view_id, DataRecord parent_record)
    {
        return new Table_fb_BudgetAccount
        {
            AccountID = Guid.NewGuid(),
            CreateDate = DateTimeOffset.UtcNow,
        }.ToRecord();
    }

    public override List<DataRecord> GetRecords(string view_id, List<DataField> filters = null)
    {
        return FBSolutionHost.DAL.fb_BudgetAccounts.OrderByDescending(i => i.CreateDate).Select(i => i.ToRecord()).ToList();
    }

    public override DataRecord GetRecord(string view_id, DataField field)
    {
        var record_id = field.Value.GetValue<Guid>();
        var dal = FBSolutionHost.DAL;
        var record = dal.fb_BudgetAccounts.Where(i => i.AccountID == record_id).FirstOrDefault();
        return record.ToRecord();
    }

    public override ChangeResponse SaveRecord(string view_id, DataRecord record, bool is_new)
    {
        var dal = FBSolutionHost.DAL;
        var target_entity = record.As<Table_fb_BudgetAccount>();

        record.ValidateValue<string>("AccountName", field_value => target_entity.AccountName.IsNotNull, "Name must be provided");

        if (record.IsInvalid)
            return new ChangeResponse
            {
                Succeeded = false,
                ErrorMessage = "Validation Errors",
                AffectedRecords = 1,
                Item = record,
            };
        
        var existing_entity = dal.fb_BudgetAccounts.Where(i => i.AccountID == target_entity.AccountID).FirstOrDefault();
        if (existing_entity == null)
        {
            dal.fb_BudgetAccounts.Add(target_entity);
        }
        else
        {
            target_entity.CopyStateTo(existing_entity);
        }
        try
        {
            dal.SaveChanges();
        }
        catch (Exception ex)
        {
            return new ChangeResponse
            {
                Succeeded = false,
                ErrorMessage = "Validation Errors",
                AffectedRecords = 0,
                Item = record,
            };
        }

        return new ChangeResponse
        {
            Succeeded = true,
            AffectedRecords = 1,
        };

        
    }

    public override List<DataRecord> SearchRecords(string view_id, string search_term, string scope = null)
    {
        var results = (from item in FBSolutionHost.DAL.fb_BudgetAccounts
                       where item.AccountName.Contains(search_term)
                       select item.ToRecord()
                       ).ToList();
        return results;
    }

    public override ChangeResponse DeleteRecord(string view_id, DataRecord parent_record, List<DataRecord> records)
    {
        var dal = FBSolutionHost.DAL;

        List<string> errors = new List<string>();
        foreach (var record in records)
        {
            try
            {
                var id = record.GetFieldValue<Guid>("AccountID");
                var existing_entity = dal.fb_BudgetAccounts.Where(i => i.AccountID == id).FirstOrDefault();
                dal.fb_BudgetAccounts.Remove(existing_entity);
            }
            catch (Exception ex)
            {
                errors.Add(ex.Message);
            }
        }

        if (errors.Count > 0)
        {
            return new ChangeResponse
            {
                Succeeded = false,
                ErrorMessage = "Some errors prevented deleting all the selected records.",
                Errors = errors,
                AffectedRecords = records.Count() - errors.Count,
            };
        }
        else
        {
            dal.SaveChanges();
            return new ChangeResponse
            {
                Succeeded = true,
                AffectedRecords = records.Count(),
            };
        }
        
    }
}
