namespace AguasPueblo.Entidades;

public class Configuracion
{
    public string NombreCompania { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public string ZonaHoraria { get; set; } = string.Empty;
    public string FormatoFecha { get; set; } = string.Empty;
    public string FormatoNumero { get; set; } = string.Empty;
    public bool VerificacionDosPasos { get; set; }
}