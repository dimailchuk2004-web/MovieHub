using System.ComponentModel.DataAnnotations;

namespace MovieHub.Models;

public class Genre
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть назву жанру")]
    public string Name { get; set; } = "";
}