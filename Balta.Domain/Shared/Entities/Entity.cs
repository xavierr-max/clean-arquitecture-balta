namespace Balta.Domain.Shared.Entities;

/// <summary>
/// Classe base abstrata que serve como molde para as entidades do domínio.
/// Garante que toda entidade tenha uma identidade própria e regras padronizadas para comparação.
/// </summary>
/// <param name="id">O identificador único (Guid) exigido no momento da criação da entidade.</param>
public abstract class Entity(Guid id) : IEquatable<Guid>
{
    #region Properties

    /// <summary>
    /// Obtém o identificador único e exclusivo desta entidade.
    /// </summary>
    /// <value>O valor do tipo Guid que foi definido no momento da criação da entidade.</value>
    public Guid Id { get; } = id;

    #endregion

    #region Equatable Implementation

    /// <summary>
    /// Compara se a entidade atual é igual ao identificador fornecido.
    /// Duas entidades são consideradas iguais se possuírem o mesmo Id.
    /// </summary>
    /// <param name="id">O identificador (Guid) que será comparado com o Id da entidade.</param>
    /// <returns>Retorna true (verdadeiro) se os identificadores forem idênticos; caso contrário, false.</returns>
    public bool Equals(Guid id) => Id == id;


    /// <summary>
    /// Gera o código hash para a entidade com base em seu identificador único.
    /// </summary>
    /// <returns>Um número inteiro de 32 bits (hash) correspondente ao Id da entidade.</returns>
    public override int GetHashCode() => Id.GetHashCode();

    #endregion
}