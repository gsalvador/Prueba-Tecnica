namespace Entitidades
{
    public class PersonaDTO
    {
        public int PersonaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public char Genero { get; set; } = 'M';
        public int Edad { get; set; } = 0;
        public string NIP { get; set; } = string.Empty;
        public string Direccion { get; set; } = string.Empty;
        public string Telefono { get; set; } = string.Empty;
    }
}