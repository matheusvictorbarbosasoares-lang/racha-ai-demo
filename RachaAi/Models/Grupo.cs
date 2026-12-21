using System.Text.Json.Serialization;

namespace RachaAi.Models;

public class Grupo
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = "";
    public string Categoria { get; set; } = "";
    public decimal Valor { get; set; }
    public List<EnvioSimulado> Envios { get; set; } = [];

    [JsonIgnore]
    public decimal TotalEnviado => Envios.Sum(envio => envio.Valor);
}

public record EnvioSimulado(decimal Valor, DateTimeOffset RealizadoEm);
