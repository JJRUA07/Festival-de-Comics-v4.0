using System.ComponentModel.DataAnnotations;

namespace FestivalComics.Models;

public class Actividad
{
    [Key]
    public int ActividadId { get; set; }

    [Required(ErrorMessage = "El nombre de la actividad es obligatorio.")]
    [StringLength(100)]
    [Display(Name = "Nombre de la actividad")]
    public string Nombre { get; set; } = string.Empty;

    [StringLength(250)]
    public string? Descripcion { get; set; }

    [Required]
    [StringLength(50)]
    public string Lugar { get; set; } = string.Empty;

    public ICollection<Persona> Personas { get; set; } = new List<Persona>();
}
