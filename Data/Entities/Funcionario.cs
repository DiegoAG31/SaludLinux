using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SaludLinux.web.Models;

namespace SaludLinux.web.Data.Entities;

[Table("Funcionarios")]
public class Funcionario : Persona
{
    [Required(ErrorMessage = "El cargo es obligatorio.")]
    [StringLength(100)]
    public string Cargo { get; set; }

    [DataType(DataType.Date)]
    [Display(Name = "Fecha de Ingreso")]
    public DateTime FechaIngreso { get; set; }

    // Relación 1 a muchos: Un funcionario puede tener varios turnos asignados
    public ICollection<Turno> TurnosAsignados { get; set; }
}
