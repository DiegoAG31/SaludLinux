using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SaludLinux.web.Models;

namespace SaludLinux.web.Data.Entities;

[Table("Afiliados")]
public class Afiliado : Persona
{
    [Required]
    [StringLength(20)]
    [Display(Name = "Número de Afiliado")]
    public string NumeroAfiliado { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Alta")]
    public DateTime FechaAlta { get; set; }

    public bool Activo { get; set; } = true;

    // Relación 1 a muchos: Un afiliado puede tener varios turnos
    public ICollection<Turno> Turnos { get; set; }
}
