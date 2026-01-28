using FxNet.Test.Application.Models.Journals;
using FxNet.Test.Domain.Entities;

namespace FxNet.Test.Application.Interfaces.Repositories;

public interface IJournalRepository
{
    Task CreateAsync(JournalEvent journalEvent, CancellationToken cancellationToken);

    Task<JournalItem?> GetByEventIdAsync(SingleJournal query, CancellationToken cancellationToken);

    Task<(IReadOnlyList<JournalItem> Items, int Count)> GetRangeAsync(
        JournalQuery query,
        JournalFilter? filter,
        CancellationToken cancellationToken);
}