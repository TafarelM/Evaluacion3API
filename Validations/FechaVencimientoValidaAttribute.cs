using System.ComponentModel.DataAnnotations;

namespace TareasAPI.Validations
{
    public class FechaVencimientoValidaAttribute : ValidationAttribute
    {
        protected override ValidationResult? IsValid(
            object? value,
            ValidationContext validationContext)
        {
            if (value is DateTime fecha)
            {
                if (fecha.Date < DateTime.Today)
                {
                    return new ValidationResult(
                        "La fecha de vencimiento no puede ser menor a la fecha actual.");
                }
            }

            return ValidationResult.Success;
        }
    }
}