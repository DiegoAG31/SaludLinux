using System.ComponentModel.DataAnnotations;

namespace SaludLinux.web.Data.Entities;

public class Caja
{
    [Key]
    public int Id { get; set; }

    public string Nombre { get; set; }

    public string Estado { get; set; } = "Cerrada";

    public string? Funcionario { get; set; }
}