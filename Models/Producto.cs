using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Producto
    {
        public int Id { get; set; }
        [Required(ErrorMessage = "NO dejar el nombre del producto en blanco")]
        public string nombre { get; set; }
        [Required(ErrorMessage = "Seleccionar una categoría del producto")]
        public string categoria { get; set;}
        [Range(1, int.MaxValue,ErrorMessage ="Elegir un valor mayor a 0")]
        public int precio { get; set;}
        [Required(ErrorMessage = "NO dejar la marca del producto en blanco")]
        public string marca { get; set;}
        public bool favorito { get; set;}
    }
}
