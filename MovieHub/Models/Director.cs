using System.ComponentModel.DataAnnotations;

namespace MovieHub.Models;

public class Director
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Вкажіть ім'я режисера")]
    public string Name { get; set; } = "";
}