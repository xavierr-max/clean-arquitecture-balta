namespace Balta.Domain.Shared.Exceptions;

/// <summary>
/// Classe base abstrata para todas as exceções de domínio da aplicação.
/// Usada para diferenciar regras de negócio violadas de erros técnicos ou de infraestrutura do sistema.
/// </summary>
/// <remarks>
/// Detalhes de implementação:
/// A herança <c>: Exception(message)</c> é o elo com o C#. Ela avisa ao .NET: "Ei, eu sou uma exceção oficial do sistema". 
/// E, ao mesmo tempo, já pega a message que recebeu e repassa direto para o construtor da classe base Exception do próprio C# cuidar.
/// </remarks>
/// <param name="message">Usa o construtor primário para exigir que, sempre que um erro de domínio nascer, ele venha acompanhado de um texto explicando o que deu errado.</param>
public abstract class DomainException(string message) 
    : Exception(message);
