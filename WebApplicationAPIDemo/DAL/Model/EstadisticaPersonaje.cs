using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAplicationAPIRestDemo.DAL.Model
{
    public class EstadisticaPersonaje
    {
        [Key]
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; }

        public int PersonajeId { get; set; }
        [ForeignKey("PersonajeId")]
        public Personaje Personaje { get; set; }

        public int VecesUsado { get; set; }
        public int KillsTotales { get; set; }
    }
}