using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebAplicationAPIRestDemo.DAL.Model
{
    public class EstadisticaGlobal
    {
        [Key]
        public int Id { get; set; }

        public int UsuarioId { get; set; }
        [ForeignKey("UsuarioId")]
        public Usuario Usuario { get; set; }

        public int PartidasJugadas { get; set; }
        public int Victorias { get; set; }
        public int Derrotas { get; set; }
    }
}