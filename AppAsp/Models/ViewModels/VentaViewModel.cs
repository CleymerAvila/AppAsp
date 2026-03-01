using System.ComponentModel.DataAnnotations;

namespace AppAsp.Models.ViewModels
{
    public class VentaViewModel
    {
        [Required]
        [Display(Name ="Producto")]
        public string CodProd { get; set; }

        [Required]
        [Display(Name = "Precio")]
        public decimal Precio { get; set; }

        [Required]
        [Display(Name = "Cantidad")]
        public int Cantidad { get; set; }
    }
}
