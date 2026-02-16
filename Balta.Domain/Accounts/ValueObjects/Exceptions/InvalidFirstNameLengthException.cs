using Balta.Domain.Shared.Exceptions;

namespace Balta.Domain.Accounts.ValueObjects.Exceptions;

/// <summary>
/// Exceção de domínio específica disparada quando o primeiro nome fornecido para o objeto de valor não respeita os limites de tamanho.
/// </summary>
/// <remarks>
/// Detalhes de implementação:
/// <list type="bullet">
/// <item>sealed: (Selada) Garante que ninguém crie outras exceções herdando desta, mantendo o controle rigoroso sobre o tipo do erro no sistema.</item>
/// <item>: DomainException(message): Faz a herança com a classe base de regras de negócio e já repassa a mensagem direto para a classe pai cuidar.</item>
/// </list>
/// </remarks>
/// <param name="message">Usa o construtor primário para exigir que o erro venha acompanhado de um texto explicando o motivo exato da falha de validação.</param>
public sealed class InvalidFirstNameLengthException(string message) 
    : DomainException(message);