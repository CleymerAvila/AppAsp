using System.ComponentModel.DataAnnotations;

namespace AppAsp.Models.ViewModels
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "El campo Email es obligatorio.")]
        public string Email { get; set; }

        [Display(Name = "Contraseña")]
        [Required(ErrorMessage = "El campo Clave es obligatorio.")]
        [DataType(DataType.Password)]
        public string Clave { get; set; }
    }
}
