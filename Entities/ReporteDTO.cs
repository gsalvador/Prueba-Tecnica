namespace Entitidades
{
    /// <summary>
    /// Data Transfer Object for Reporte.
    /// </summary>
    public class ReporteDTO
    {
        public DateTime FechaInicio { get; set; }
        public DateTime FechaFin { get; set; }

        // Foreign key to Clientes
        public int ClienteId { get; set; }
    }
}