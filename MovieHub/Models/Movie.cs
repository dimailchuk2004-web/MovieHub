using System.ComponentModel.DataAnnotations;

namespace MovieHub.Models;

public class Movie
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву фільму")]
    [StringLength(200, ErrorMessage = "Назва задовга: максимум 200 символів")]
    public string Title { get; set; } = "";

    [Required(ErrorMessage = "Вкажіть жанр фільму")]
    [StringLength(100, ErrorMessage = "Жанр задовгий: максимум 100 символів")]
    public string Genre { get; set; } = "";

    public DateOnly ReleaseDate { get; set; }

    public DateOnly AddedOn { get; set; }

    [Range(1, 600, ErrorMessage = "Тривалість має бути від 1 до 600 хвилин")]
    public int DurationMinutes { get; set; }

    [Range(0, 10, ErrorMessage = "Рейтинг має бути від 0 до 10")]
    public decimal? Rating { get; set; }

    [StringLength(1000, ErrorMessage = "Опис задовгий: максимум 1000 символів")]
    public string? Description { get; set; }

    public MovieStatus Status { get; set; }
}
