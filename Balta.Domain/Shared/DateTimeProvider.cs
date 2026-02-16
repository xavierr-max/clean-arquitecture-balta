using Balta.Domain.Shared.Abstractions;

namespace Balta.Domain.Shared;

/// <summary>
/// Implementação concreta e oficial do provedor de tempo para uso em produção.
/// </summary>
/// <remarks>
/// Detalhes de implementação:
/// <list type="bullet">
/// <item>Produção: Ao contrário do Mock usado nos testes, esta classe consulta o relógio real do sistema (hardware/SO).</item>
/// <item>UTC: Retorna sempre o Tempo Universal Coordenado (DateTime.UtcNow), o que é a melhor prática para salvar datas no banco de dados, evitando bugs de fuso horário entre servidores em diferentes países.</item>
/// </list>
/// </remarks>
public class DateTimeProvider : IDateTimeProvider
{
    /// <summary>
    /// Obtém a data e hora atual do sistema em formato UTC.
    /// </summary>
    public DateTime UtcNow { get; } = DateTime.UtcNow;
}