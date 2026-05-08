using System.ComponentModel.DataAnnotations;

namespace WebAplicationAPIRestDemo.DAL.Model
{
    public class Personaje
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Nombre { get; set; }
    }
}