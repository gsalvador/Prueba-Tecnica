namespace Entitidades
{
    public class ClienteDTO
    {
        public int ClienteId { get; set; }
        public string Clave { get; set; } = string.Empty;
        public int PersonaId { get; set; }
        public bool Estado { get; set; } = true;
    }
}