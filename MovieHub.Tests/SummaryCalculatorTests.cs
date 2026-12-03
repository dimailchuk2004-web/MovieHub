using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using MovieHub.Data;
using MovieHub.Models;
using MovieHub.Services;

namespace MovieHub.Tests;

public class SummaryCalculatorTests : IDisposable
{
    private readonly SqliteConnection connection;
    private readonly MovieHubContext db;

    public SummaryCalculatorTests()
    {
        connection = new SqliteConnection("Data Source=:memory:");
        connection.Open();

        var options = new DbContextOptionsBuilder<MovieHubContext>()
            .UseSqlite(connection)
            .Options;

        db = new MovieHubContext(options);
        db.Database.EnsureCreated();
    }

    public void Dispose()
    {
        db.Dispose();
        connection.Dispose();
    }

    // ---------- допоміжні методи: усі обов'язкові поля задаються тут ----------

    private Director NewDirector(string name)
    {
        var director = new Director { Name = name };
        db.Directors.Add(director);
        return director;
    }

    private Genre NewGenre(string name)
    {
        var genre = new Genre { Name = name };
        db.Genres.Add(genre);
        return genre;
    }

    private Movie NewMovie(string title, Director director, Genre genre,
                           int year, int month, int minutes)
    {
        var movie = new Movie
        {
            Title = title,
            ReleaseDate = new DateOnly(year, month, 1), // якщо в тебе DateTime: new DateTime(year, month, 1)
            DurationMinutes = minutes,
            Director = director,
            Genre = genre
            // сюди додай інші обов'язкові поля, якщо компілятор їх вимагатиме
        };
        db.Movies.Add(movie);
        return movie;
    }

    // ---------- тести ----------

    [Fact]
    public async Task ByDirectorForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator.ByDirectorAsync(db.Movies);

        Assert.Empty(result);
    }

    [Fact]
    public async Task ByMonthForEmptySetReturnsNoRows()
    {
        var result = await SummaryCalculator.ByMonthAsync(db.Movies);

        Assert.Empty(result);
    }

    [Fact]
    public async Task TotalForEmptySetReturnsZeros()
    {
        var result = await SummaryCalculator.TotalAsync(db.Movies);

        Assert.Equal(0, result.Count);
        Assert.Equal(0, result.Total);
    }

    [Fact]
    public async Task MoviesOfOneDirectorMergeIntoSingleRow()
    {
        var director = NewDirector("Нолан");
        var genre = NewGenre("Фантастика");
        NewMovie("Початок", director, genre, 2024, 3, 148);
        NewMovie("Інтерстеллар", director, genre, 2024, 4, 169);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByDirectorAsync(db.Movies);

        var row = Assert.Single(result);
        Assert.Equal("Нолан", row.Name);
        Assert.Equal(2, row.Count);
        Assert.Equal(317, row.Total);
    }

    [Theory]
    [InlineData(100, 150, 250)]
    [InlineData(90, 120, 210)]
    [InlineData(1, 1, 2)]
    public async Task TotalMinutesEqualSumOfDurations(int first, int second, int expected)
    {
        var director = NewDirector("Спілберг");
        var genre = NewGenre("Драма");
        NewMovie("Фільм 1", director, genre, 2024, 1, first);
        NewMovie("Фільм 2", director, genre, 2024, 2, second);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByDirectorAsync(db.Movies);

        Assert.Equal(expected, Assert.Single(result).Total);
    }

    [Fact]
    public async Task MoviesOfDifferentMonthsFallIntoDifferentRows()
    {
        var director = NewDirector("Вільнев");
        var genre = NewGenre("Фантастика");
        NewMovie("Фільм Б", director, genre, 2025, 1, 100);
        NewMovie("Фільм А", director, genre, 2024, 12, 120);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByMonthAsync(db.Movies);

        Assert.Equal(2, result.Count);
        Assert.Equal("12.2024", result[0].Name);
        Assert.Equal("01.2025", result[1].Name);
    }

    [Fact]
    public async Task SingleMovieGivesOneRowWithCountOne()
    {
        var director = NewDirector("Скорсезе");
        var genre = NewGenre("Трилер");
        NewMovie("Острів проклятих", director, genre, 2024, 6, 138);
        await db.SaveChangesAsync();

        var result = await SummaryCalculator.ByDirectorAsync(db.Movies);

        var row = Assert.Single(result);
        Assert.Equal(1, row.Count);
        Assert.Equal(138, row.Total);
    }
}