using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal partial class BudgetParticipantManager : ActivityManager
{
    public override DataRecord OnNew(string view_id, DataRecord parent_record)
    {
        return new Table_fb_BudgetParticipant
        {
            ParticipantID = Guid.NewGuid(),
            AccountID = Guid.Empty,
            CreateDate = DateTimeOffset.UtcNow,
        }.ToRecord();
    }

    public override List<DataRecord> GetRecords(string view_id, List<DataField> filters = null)
    {
        return FBSolutionHost.DAL.fb_BudgetParticipants.OrderByDescending(i => i.CreateDate).Select(i => i.ToRecord()).ToList();
    }

    public override DataRecord GetRecord(string view_id, DataField field)
    {
        
        var record_id = field.Value.GetValue<Guid>();
        var dal = FBSolutionHost.DAL;
        var record = dal.fb_BudgetParticipants.Where(i => i.ParticipantID == record_id).FirstOrDefault();
        //Logger.LogError($"{view_id}\n{record.Serialize(s)}");
        return record.ToRecord();
    }

    public override ChangeResponse SaveRecord(string view_id, DataRecord record, bool is_new)
    {
        var dal = FBSolutionHost.DAL;
        var target_entity = record.As<Table_fb_BudgetParticipant>();
        

        record.ValidateValue<string>("FirsName", field_value => target_entity.FirstName.IsNotNull, "First Name must be provided");
        record.ValidateValue<string>("LastName", field_value => target_entity.LastName.IsNotNull, "Last Name must be provided");
        record.ValidateValue<string>("Email", field_value => target_entity.Email.IsNotNull, "Email must be provided");
        record.ValidateValue<string>("Passcode", field_value => target_entity.Passcode.IsNotNull, "Passcode must be provided");

        if (record.IsInvalid)
            return new ChangeResponse
            {
                Succeeded = false,
                ErrorMessage = "Validation Errors",
                AffectedRecords = 1,
                Item = record,
            };
        
        var existing_entity = dal.fb_BudgetParticipants.Where(i => i.ParticipantID == target_entity.ParticipantID).FirstOrDefault();
        if (existing_entity == null)
        {
            dal.fb_BudgetParticipants.Add(target_entity);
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
        var results = (from item in FBSolutionHost.DAL.fb_BudgetParticipants
                       where item.FirstName.Contains(search_term)
                       where item.LastName.Contains(search_term)
                       where item.Email.Contains(search_term)
                       where item.Passcode.Contains(search_term)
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
                var id = record.GetFieldValue<Guid>("ParticipantID");
                var existing_entity = dal.fb_BudgetParticipants.Where(i => i.ParticipantID == id).FirstOrDefault();
                dal.fb_BudgetParticipants.Remove(existing_entity);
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
