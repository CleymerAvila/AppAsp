using System.ComponentModel.DataAnnotations;

namespace AppAsp.Models.ViewModels
{
    public class ProductoViewModel
    {
        [Required]
        [Display(Name = "Código del Producto")]
        public string CodProd { get; set; }
        [Required]
        [Display(Name = "Nombre")]
        public string Nombre { get; set;  }
        [Required]
        [Display(Name = "Existencia o Stock")]
        public int Existencia { get; set; }
    }
}
