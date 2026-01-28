using AutoMapper;
using AutoMapper.QueryableExtensions;
using FxNet.Test.Application.Interfaces.Repositories;
using FxNet.Test.Application.Models.Journals;
using FxNet.Test.Domain.Entities;
using FxNet.Test.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FxNet.Test.Infrastructure.Repositories;

public class JournalRepository : IJournalRepository
{
    private readonly AppDbContext _dbContext;
    private readonly IMapper _mapper;

    public JournalRepository(AppDbContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }


    public async Task CreateAsync(JournalEvent journalEvent, CancellationToken cancellationToken)
    {
        await _dbContext.JournalEvents.AddAsync(journalEvent, cancellationToken);

        await _dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task<JournalItem?> GetByEventIdAsync(SingleJournal query, CancellationToken cancellationToken)
    {
        return await _dbContext.JournalEvents
            .AsNoTracking()
            .Where(x => x.EventId == query.EventId)
            .ProjectTo<JournalItem>(_mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<JournalItem> Items, int Count)> GetRangeAsync(JournalQuery request,
        JournalFilter? filter, CancellationToken cancellationToken)
    {
        var query = _dbContext.JournalEvents.AsNoTracking();

        if (filter?.From != null)
        {
            query = query.Where(x => x.CreatedAt >= filter.From.Value);
        }

        if (filter?.To != null)
        {
            query = query.Where(x => x.CreatedAt <= filter.To.Value);
        }

        if (!string.IsNullOrWhiteSpace(filter?.Search))
        {
            query = query.Where(x => x.Text.Contains(filter.Search) || x.Parameters.Contains(filter.Search));
        }

        query = query
            .OrderByDescending(x => x.CreatedAt)
            .Skip(request.Skip)
            .Take(request.Take);

        var count = await query.CountAsync(cancellationToken);
        var items = await query
            .ProjectTo<JournalItem>(_mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return (items, count);
    }
}