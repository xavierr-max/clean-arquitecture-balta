using Balta.Domain.Shared.Abstractions;
using Balta.Domain.Shared.ValueObjects;

namespace Balta.Domain.Accounts.ValueObjects;

public sealed record Tracker : ValueObject
{
    #region Constructor

    private Tracker(DateTime createdAtUtc, DateTime updatedAtUtc)
    {
        CreatedAtUtc = createdAtUtc;
        UpdateAtUtc = updatedAtUtc;
    }

    #endregion

    #region Factories

    /// <summary>
    /// Método fábrica responsável por criar uma nova instância de rastreamento (Tracker) com as datas sincronizadas.
    /// </summary>
    /// <remarks>
    /// Detalhes de implementação:
    /// <list type="bullet">
    /// <item>Injeção de Dependência: O método exige um IDateTimeProvider em vez de usar DateTime.UtcNow diretamente. Isso permite que, nos testes, passemos uma data fixa para garantir que o objeto foi criado no momento exato esperado.</item>
    /// <item>Sincronização: No momento da criação, tanto a 'Data de Criação' quanto a 'Data de Atualização' recebem exatamente o mesmo valor do provedor, garantindo consistência temporal.</item>
    /// </list>
    /// </remarks>
    /// <param name="dateTimeProvider">O serviço ou contrato responsável por fornecer a data e hora atual (UTC) de forma testável.</param>
    /// <returns>Uma nova instância de Tracker com as datas de criação e atualização definidas para o agora.</returns>
    public static Tracker Create(IDateTimeProvider dateTimeProvider)
        => new Tracker(dateTimeProvider.UtcNow, dateTimeProvider.UtcNow);

    public static Tracker Create(DateTime createdAtUtc, DateTime updatedAtUtc)
        => new Tracker(createdAtUtc, updatedAtUtc);

    #endregion

    #region propreties

    public DateTime CreatedAtUtc { get; }
    public DateTime UpdateAtUtc { get; private set; }

    #endregion

    #region Public Methods

    public void Update(IDateTimeProvider dateTimeProvider)
        => UpdateAtUtc = dateTimeProvider.UtcNow;

    #endregion
}