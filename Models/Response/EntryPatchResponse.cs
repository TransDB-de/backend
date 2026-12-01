using MongoDB.Bson;
using transdb_backend_net.Models.Database;

namespace transdb_backend_net.Models.Response;

public class PublicEntryPatch(EntryPatch patch, string entryName)
{
    public ObjectId Id => patch.Id;
    
    public ObjectId EntryId => patch.EntryId;
    
    public EEntryPatchStatus Status => patch.Status;
    
    public EEntryPatchType Type => patch.Type;
    
    public string Comment => patch.Comment;
    
    public string? UserId => patch.UserId;

    public DateTime Timestamp => patch.Timestamp;

    public string EntryName => entryName;
}

public class EntryPatchResponse(EntryPatch patch, string token)
{
    public string RevocationToken { get; } = token;
    public ObjectId PatchId { get; } = patch.Id;
}

public class EntryPatchDetailResponse(EntryPatch patch, Entry currentEntry)
{
    public EntryPatch Patch { get; } = patch;

    public PublicEntryResponse CurrentEntry { get; } = new(currentEntry);
}