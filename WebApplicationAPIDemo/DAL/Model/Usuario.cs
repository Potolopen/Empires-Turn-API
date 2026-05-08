namespace WebAplicationAPIRestDemo.DAL.Model
{
    public class Usuario
    {
        public int Id { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }

    // Aprovechamos para crear una clase auxiliar que usaremos 
    // para recibir los datos exactos que envíe Unity.
    public class LoginRequest
    {
        public string Nombre { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
