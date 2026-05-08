using System.Linq;
using WebAplicationAPIRestDemo.DAL.Model;
using WebAplicationAPIRestDemo.DAL.Persistence; // Corregido para que encuentre el AppDbContext

namespace WebAplicationAPIRestDemo.DAL.Service
{
    public interface IUserService
    {
        (bool exito, string mensaje) Registrar(string nombre, string password);
        (bool exito, string mensaje, int? usuarioId) Login(string nombre, string password);
    }

    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService(AppDbContext context)
        {
            _context = context;
        }

        public (bool exito, string mensaje) Registrar(string nombre, string password)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(password))
                return (false, "Nombre y contraseña obligatorios.");

            if (_context.Usuarios.Any(u => u.Nombre == nombre))
                return (false, "El nombre de usuario ya está en uso.");

            // Generamos el Hash seguro a partir de la contraseña que llega de Unity
            string passwordHasheada = BCrypt.Net.BCrypt.HashPassword(password);

            // Guardamos el Hash en la base de datos, NO la contraseña real
            var nuevoUsuario = new Usuario { Nombre = nombre, Password = passwordHasheada };
            _context.Usuarios.Add(nuevoUsuario);
            _context.SaveChanges();

            return (true, "¡Usuario registrado correctamente!");
        }

        public (bool exito, string mensaje, int? usuarioId) Login(string nombre, string password)
        {
            if (string.IsNullOrWhiteSpace(nombre) || string.IsNullOrWhiteSpace(password))
                return (false, "Nombre y contraseña obligatorios.", null);

            // 1. Buscamos al usuario SOLO por su nombre
            var usuario = _context.Usuarios.FirstOrDefault(u => u.Nombre == nombre);

            // 2. Si no existe, o si la contraseña no coincide con el Hash, le echamos
            if (usuario == null || !BCrypt.Net.BCrypt.Verify(password, usuario.Password))
            {
                return (false, "Usuario o contraseña incorrectos", null);
            }

            // 3. Si llega aquí, es que todo es correcto
            return (true, "Login exitoso", usuario.Id);
        }
    }
}