using Microsoft.EntityFrameworkCore;
using MovieHub.Models;

namespace MovieHub.Services;

public record SummaryRow(string Name, int Count, int Total);

public static class SummaryCalculator
{
    // показник 1: за довідником (режисером)
    public static async Task<List<SummaryRow>> ByDirectorAsync(
        IQueryable<Movie> query) =>
        await query
            .GroupBy(x => x.Director!.Name)
            .OrderByDescending(g => g.Sum(x => x.DurationMinutes))
            .Select(g => new SummaryRow(
                g.Key, g.Count(), g.Sum(x => x.DurationMinutes)))
            .ToListAsync();

    // показник 2: за періодом (місяць виходу)
    public static async Task<List<SummaryRow>> ByMonthAsync(
        IQueryable<Movie> query)
    {
        var raw = await query
            .GroupBy(x => new { x.ReleaseDate.Year, x.ReleaseDate.Month })
            .Select(g => new
            {
                g.Key.Year,
                g.Key.Month,
                Count = g.Count(),
                Total = g.Sum(x => x.DurationMinutes)
            })
            .ToListAsync();

        return raw
            .OrderBy(r => r.Year).ThenBy(r => r.Month)
            .Select(r => new SummaryRow(
                $"{r.Month:D2}.{r.Year}", r.Count, r.Total))
            .ToList();
    }

    // показник 3: загальний підсумок
    public static async Task<SummaryRow> TotalAsync(
        IQueryable<Movie> query) =>
        new SummaryRow(
            "Усього",
            await query.CountAsync(),
            await query.SumAsync(x => x.DurationMinutes));
}