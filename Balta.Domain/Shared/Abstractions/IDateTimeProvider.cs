namespace Balta.Domain.Shared.Abstractions;

/// <summary>
/// Define um contrato para o fornecimento de datas e horas, abstraindo o relógio do sistema.
/// </summary>
/// <remarks>
/// Detalhes de arquitetura:
/// <list type="bullet">
/// <item>Abstração: Evita o uso direto de DateTime.UtcNow ou DateTime.Now dentro das regras de negócio.</item>
/// <item>Testabilidade: Permite a injeção de dependência de um provedor de tempo "fixo" durante os testes de unidade. Isso garante que testes dependentes de tempo (como verificação de tokens expirados) sejam determinísticos e nunca falhem aleatoriamente.</item>
/// </list>
/// </remarks>
public interface IDateTimeProvider
{
    #region Properties

    /// <summary>
    /// Obtém a data e hora atual no formato UTC (Tempo Universal Coordenado).
    /// </summary>
    DateTime UtcNow { get; }

    #endregion
}