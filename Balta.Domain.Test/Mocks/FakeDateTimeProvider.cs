using Balta.Domain.Shared.Abstractions;

namespace Balta.Domain.Test.Mocks;

/// <summary>
/// Implementação simulada (Mock) do provedor de tempo, utilizada exclusivamente no ambiente de testes de unidade.
/// </summary>
/// <remarks>
/// Detalhes de implementação e uso:
/// <list type="bullet">
/// <item>Test.Mocks: Esta classe não deve ser usada em produção. Ela serve apenas para criar cenários de teste controlados.</item>
/// <item>Previsibilidade: Ao contrário do relógio do sistema (que muda a cada milissegundo), este provedor permite fixar uma data e hora para que o teste seja sempre igual e nunca falhe aleatoriamente.</item>
/// </list>
/// </remarks>
public class FakeDateTimeProvider : IDateTimeProvider
{
    /// <summary>
    /// Obtém a data e hora simulada para o contexto do teste atual.
    /// </summary>
    public DateTime UtcNow { get; } = new(2026, 02, 01, 7, 45, 32, DateTimeKind.Utc);
}