using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SaludLinux.web.Data.Entities;

[Table("Turnos")]
public class Turno
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int Id { get; set; }

    [Required]
    [DataType(DataType.DateTime)]
    [Display(Name = "Fecha y Hora del Turno")]
    public DateTime FechaHora { get; set; }

    [Required]
    [StringLength(20)]
    public string Estado { get; set; } = "Pendiente";

    // Relaciones
    [Required]
    [ForeignKey("Afiliado")]
    public int AfiliadoId { get; set; }
    public Afiliado Afiliado { get; set; }

    [Required]
    [ForeignKey("Funcionario")]
    public int FuncionarioId { get; set; }
    public Funcionario Funcionario { get; set; }
}
