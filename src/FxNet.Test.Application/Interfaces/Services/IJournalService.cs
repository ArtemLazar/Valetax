using FxNet.Test.Application.Models;
using FxNet.Test.Application.Models.Journals;

namespace FxNet.Test.Application.Interfaces.Services;

public interface IJournalService
{
    Task<RangeResult<JournalItem>> GetRangeAsync(JournalQuery query, JournalFilter? filter, CancellationToken ct);

    Task<JournalItem?> GetSingleAsync(SingleJournal query, CancellationToken ct);
}