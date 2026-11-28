using System.ComponentModel.DataAnnotations;

namespace FestivalComics.Models;

public class Persona
{
    [Key]
    public int IdPersona { get; set; }

    [Required(ErrorMessage = "El nombre es obligatorio.")]
    [StringLength(60)]
    public string Nombre { get; set; } = string.Empty;

    [Required(ErrorMessage = "El apellido es obligatorio.")]
    [StringLength(60)]
    public string Apellido { get; set; } = string.Empty;

    [Range(1, 110, ErrorMessage = "Ingresa una edad válida.")]
    public int Edad { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Selecciona una actividad.")]
    [Display(Name = "Actividad del festival")]
    public int ActividadId { get; set; }

    public Actividad? Actividad { get; set; }
}
