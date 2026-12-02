using MongoDB.Bson;
using MongoDB.Driver;
using transdb_backend_net.Models.Database;

namespace transdb_backend_net.Models.Request;

public enum EEntryPatchStatusFilter
{
    All,
    Open,
    Finished,
}

public record EntryPatchDatabaseFilter(FilterDefinition<EntryPatch> Filters, SortDefinition<EntryPatch> Sort);

public class EntryPatchFilterRequest
{
    public ObjectId? EntryId { get; set; }
    
    public EEntryPatchStatusFilter? Status { get; set; }

    public int Page { get; set; } = 0;
    
    public EntryPatchDatabaseFilter GetDatabaseFilters()
    {
        var filters = new List<FilterDefinition<EntryPatch>>();
        var sort = Builders<EntryPatch>.Sort.Descending(p => p.Timestamp);

        switch (this.Status)
        {
            case EEntryPatchStatusFilter.All:
            {
                break;
            }
            case EEntryPatchStatusFilter.Open:
            {
                filters.Add(Builders<EntryPatch>.Filter.Eq(p => p.Status, EEntryPatchStatus.Open));
                sort = Builders<EntryPatch>.Sort.Ascending(p => p.Timestamp);
                break;
            }
            case EEntryPatchStatusFilter.Finished:
            {
                filters.Add(Builders<EntryPatch>.Filter.Eq(p => p.Status, EEntryPatchStatus.Accepted));
                break;
            }
            default:
            {
                break;
            }
        }

        if (this.EntryId != null)
        {
            filters.Add(Builders<EntryPatch>.Filter.Eq(p => p.EntryId, this.EntryId));
        }

        return new EntryPatchDatabaseFilter(
            filters.Count == 0
                ? Builders<EntryPatch>.Filter.Empty
                : Builders<EntryPatch>.Filter.And(filters), 
            sort);
    }
}