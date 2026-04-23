using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace ejercicio3taller3.models
{
    public class Categoria
    {
        public int Id { get; set; }
        [MaxLength(100, ErrorMessage = "El nombre no puede superar los 100 caracteres")]

        public string? Name { get; set; }
        [MaxLength(250, ErrorMessage = "La descripción no puede superar los 250 caracteres")]

        public string? Description { get; set; }

        [JsonIgnore]

        public ICollection<Producto> Productos { get; set; } = new List<Producto>();
    }
}
