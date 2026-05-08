using System.Collections.Generic;
using System.Linq;
using WebAplicationAPIRestDemo.DAL.Model;
using WebAplicationAPIRestDemo.DAL.Persistence;

namespace WebAplicationAPIRestDemo.DAL.Service
{
    // 1. DTOs: La forma del paquete que enviará Unity
    public class FinPartidaDto
    {
        public int UsuarioId { get; set; }
        public bool EsVictoria { get; set; } // true si ganó, false si perdió
        public List<PersonajePartidaDto> Personajes { get; set; } // Lista con los 6 personajes
    }

    public class PersonajePartidaDto
    {
        public int PersonajeId { get; set; }
        public int Kills { get; set; }
    }

    public class ResumenEstadisticasDto
    {
        public int PartidasJugadas { get; set; }
        public int Victorias { get; set; }
        public int Derrotas { get; set; }
        public List<ResumenPersonajeDto> Personajes { get; set; } = new List<ResumenPersonajeDto>();
    }

    public class ResumenPersonajeDto
    {
        public int PersonajeId { get; set; }
        public int KillsTotales { get; set; }
        public int VecesUsado { get; set; }
    }

    // 2. El Servicio que hace el trabajo pesado
    public class StatsService
    {
        private readonly AppDbContext _context;

        public StatsService(AppDbContext context)
        {
            _context = context;
        }

        public void GuardarResultadoPartida(FinPartidaDto datos)
        {
            // --- A. ACTUALIZAR ESTADÍSTICAS GLOBALES ---
            // Buscamos el cajón global de este jugador
            var statsGlobales = _context.EstadisticasGlobales
                .FirstOrDefault(e => e.UsuarioId == datos.UsuarioId);

            // Si es la primera vez que juega, le creamos su ficha desde cero
            if (statsGlobales == null)
            {
                statsGlobales = new EstadisticaGlobal
                {
                    UsuarioId = datos.UsuarioId,
                    PartidasJugadas = 0,
                    Victorias = 0,
                    Derrotas = 0
                };
                _context.EstadisticasGlobales.Add(statsGlobales);
            }

            // Sumamos la partida jugada y comprobamos si ganó o perdió
            statsGlobales.PartidasJugadas++;
            if (datos.EsVictoria)
            {
                statsGlobales.Victorias++;
            }
            else
            {
                statsGlobales.Derrotas++;
            }

            // --- B. ACTUALIZAR ESTADÍSTICAS DE PERSONAJES ---
            // Recorremos los 6 héroes que Unity nos ha pasado en el paquete
            foreach (var pj in datos.Personajes)
            {
                // Buscamos si el jugador ya había usado a este héroe antes
                var statsPj = _context.EstadisticasPersonajes
                    .FirstOrDefault(e => e.UsuarioId == datos.UsuarioId && e.PersonajeId == pj.PersonajeId);

                // Si nunca lo había usado, le creamos su ficha para este héroe
                if (statsPj == null)
                {
                    statsPj = new EstadisticaPersonaje
                    {
                        UsuarioId = datos.UsuarioId,
                        PersonajeId = pj.PersonajeId,
                        VecesUsado = 0,
                        KillsTotales = 0
                    };
                    _context.EstadisticasPersonajes.Add(statsPj);
                }

                // Sumamos un uso de partida y las kills que haya hecho
                statsPj.VecesUsado++;
                statsPj.KillsTotales += pj.Kills;
            }

            // --- C. GUARDAR CAMBIOS ---
            // Le decimos a Entity Framework que ejecute todo esto en SQLite
            _context.SaveChanges();
        }

        // Extraer datos para el Menú de Unity
        public ResumenEstadisticasDto ObtenerEstadisticasUsuario(int usuarioId)
        {
            // 1. Buscamos el resumen global del usuario
            var statsGlobales = _context.EstadisticasGlobales.FirstOrDefault(e => e.UsuarioId == usuarioId);

            // Si el jugador es nuevo y no tiene partidas, le devolvemos una caja vacía (todo a 0)
            if (statsGlobales == null) return new ResumenEstadisticasDto();

            // 2. Buscamos la lista de todos sus personajes jugados
            var statsPersonajes = _context.EstadisticasPersonajes
                .Where(p => p.UsuarioId == usuarioId)
                .Select(p => new ResumenPersonajeDto
                {
                    PersonajeId = p.PersonajeId,
                    KillsTotales = p.KillsTotales,
                    VecesUsado = p.VecesUsado
                })
                .ToList();

            // 3. Lo empaquetamos todo junto y se lo damos a statsController
            return new ResumenEstadisticasDto
            {
                PartidasJugadas = statsGlobales.PartidasJugadas,
                Victorias = statsGlobales.Victorias,
                Derrotas = statsGlobales.Derrotas,
                Personajes = statsPersonajes
            };
        }
    }
}