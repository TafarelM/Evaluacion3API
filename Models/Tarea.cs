using System.ComponentModel.DataAnnotations;
using TareasAPI.Validations;


namespace TareasAPI.Models
{
    public class Tarea
    {
        public int Id { get; set; }

        [Required]
        public string Titulo { get; set; } = string.Empty;

        public string? Descripcion { get; set; }

        [Required]
        public EstadoTarea Estado { get; set; }

        [Required]
        public PrioridadTarea Prioridad { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        [Required]
        [FechaVencimientoValida]
       public DateTime FechaVencimiento { get; set; }
    }
}