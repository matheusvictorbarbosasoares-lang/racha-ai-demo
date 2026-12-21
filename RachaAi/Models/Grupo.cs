using System.Globalization;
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

    [JsonIgnore]
    public bool APagar => Valor < 0;

    [JsonIgnore]
    public bool AReceber => Valor > 0;

    [JsonIgnore]
    public bool TemMeta => APagar || AReceber;

    [JsonIgnore]
    public decimal Meta => Math.Abs(Valor);

    [JsonIgnore]
    public decimal Pendente => TemMeta ? Math.Max(Meta - TotalEnviado, 0m) : 0m;

    [JsonIgnore]
    public bool MetaAtingida => TemMeta && Pendente == 0m;

    [JsonIgnore]
    public decimal Excedente => TemMeta ? Math.Max(TotalEnviado - Meta, 0m) : 0m;

    [JsonIgnore]
    public TipoGrupo Tipo => APagar ? TipoGrupo.APagar : AReceber ? TipoGrupo.AReceber : TipoGrupo.SemValor;

}

public enum TipoGrupo { SemValor, APagar, AReceber }

public record EnvioSimulado(decimal Valor, DateTimeOffset RealizadoEm);

// These separators are part of the demo's BRL UI and never come from the browser's locale.
public static class Reais
{
    private static readonly NumberFormatInfo Formato = new()
    {
        NumberDecimalSeparator = ",",
        NumberGroupSeparator = ".",
        NumberGroupSizes = [3]
    };

    public static string Formatar(decimal valor) =>
        (valor < 0 ? "-" : "") + "R$\u00A0" + Math.Abs(valor).ToString("#,##0.00", Formato);
}
