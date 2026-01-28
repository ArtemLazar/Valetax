using FxNet.Test.Application.Interfaces.Repositories;
using FxNet.Test.Application.Interfaces.Services;
using FxNet.Test.Application.Models;
using FxNet.Test.Application.Models.Journals;

namespace FxNet.Test.Application.Services;

public class JournalService : IJournalService
{
    private readonly IJournalRepository _journalRepository;

    public JournalService(IJournalRepository journalRepository)
    {
        _journalRepository = journalRepository;
    }

    public async Task<RangeResult<JournalItem>> GetRangeAsync(JournalQuery query, JournalFilter? filter,
        CancellationToken ct)
    {
        var (items, count) = await _journalRepository.GetRangeAsync(query, filter, ct);

        return new RangeResult<JournalItem>
        {
            Skip = query.Skip,
            Count = count,
            Items = items
        };
    }

    public async Task<JournalItem?> GetSingleAsync(SingleJournal query, CancellationToken ct)
    {
        return await _journalRepository.GetByEventIdAsync(query, ct);
    }
}