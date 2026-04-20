using Microsoft.Identity.Client;
using System;
using System.Collections.Generic;
using System.Text;

namespace FamilyBudgetAgent;

internal partial class ExpenseEntryManager : ActivityManager
{
    public override DataRecord OnNew(string view_id, DataRecord parent_record)
    {
        return new Table_fb_ExpenseEntry
        {
            EntryID = Guid.NewGuid(),
            ParticipantID = Guid.Empty,
            AccountID = Guid.Empty,
            CreateDate = DateTimeOffset.UtcNow,
        }.ToRecord();
    }

    public override List<DataRecord> GetRecords(string view_id, List<DataField> filters = null)
    {
        var dal = FBSolutionHost.DAL;
        var records = (from item in dal.fb_ExpenseEntries
                       join participant in dal.fb_BudgetParticipants on item.ParticipantID equals participant.ParticipantID
                       orderby item.CreateDate descending
                       select item.ToRecord()
                            .AddField("FirstName", participant.FirstName)
                            .AddField("LastName", participant.LastName)
                        ).ToList();
        return records;
    }

    public override DataRecord GetRecord(string view_id, DataField field)
    {
        var record_id = field.Value.GetValue<Guid>();
        var dal = FBSolutionHost.DAL;
        var record = (from item in dal.fb_ExpenseEntries
                      join participant in dal.fb_BudgetParticipants on item.ParticipantID equals participant.ParticipantID
                      orderby item.CreateDate descending
                      where item.EntryID == record_id
                      select item.ToRecord()
                           .AddField("FirstName", participant.FirstName)
                           .AddField("LastName", participant.LastName)
                   ).FirstOrDefault();

        //var record = dal.fb_ExpenseEntries.Where(i => i.EntryID == record_id).FirstOrDefault();
        return record;
    }

    public override ChangeResponse SaveRecord(string view_id, DataRecord record, bool is_new)
    {
        var dal = FBSolutionHost.DAL;
        var target_entity = record.As<Table_fb_ExpenseEntry>();


        record.ValidateValue<string>("Reason", field_value => field_value.IsNotNull, "Reason must be provided");
        record.ValidateValue<string>("Category", field_value => field_value.IsNotNull, "Category must be provided");
        //record.ValidateValue<string>("Notes", field_value => field_value.IsNotNull, "Notes must be provided");
        record.ValidateValue<double>("Amount", field_value => field_value > 0, "Amount must be greater than 0");

        if (record.IsInvalid)
            return new ChangeResponse
            {
                Succeeded = false,
                ErrorMessage = "Validation Errors",
                AffectedRecords = 1,
                Item = record,
            };

        var participant = dal.fb_BudgetParticipants.Where(i => i.ParticipantID == target_entity.ParticipantID).FirstOrDefault();
        var existing_entity = dal.fb_ExpenseEntries.Where(i => i.EntryID == target_entity.EntryID).FirstOrDefault();
        if (existing_entity == null)
        {
            target_entity.AccountID = participant.AccountID;
            dal.fb_ExpenseEntries.Add(target_entity);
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
        var results = (from item in FBSolutionHost.DAL.fb_ExpenseEntries
                       where item.Reason.Contains(search_term)
                       where item.Notes.Contains(search_term)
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
                var id = record.GetFieldValue<Guid>("EntryID");
                var existing_entity = dal.fb_ExpenseEntries.Where(i => i.EntryID == id).FirstOrDefault();
                dal.fb_ExpenseEntries.Remove(existing_entity);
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
