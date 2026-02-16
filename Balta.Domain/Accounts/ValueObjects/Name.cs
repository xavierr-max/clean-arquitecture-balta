using Balta.Domain.Accounts.ValueObjects.Exceptions;
using Balta.Domain.Shared.ValueObjects;

namespace Balta.Domain.Accounts.ValueObjects;

/// <summary>
/// Representa o Objeto de Valor (Value Object) do nome de um usuário ou estudante.
/// </summary>
/// <remarks>
/// <strong>Detalhes técnicos da estrutura:</strong>
/// <list type="bullet">
/// <item><strong>Sealed:</strong> (Selado) Impede que outras classes herdem deste objeto. Isso protege a estrutura, garantindo que ninguém crie variações indesejadas deste Objeto de Valor.</item>
/// <item><strong>Record:</strong> Uma estrutura moderna do C# focada em dados imutáveis (que não podem ser alterados após criados). Ele garante automaticamente que a comparação entre dois nomes seja feita pelos valores textuais que eles guardam, e não pelo espaço que ocupam na memória.</item>
/// </list>
/// </remarks>
public sealed record Name : ValueObject
{
    #region Constants

    public const int MinLength = 3;
    public const int MaxLength = 60;

    #endregion

    #region Constructor

    private Name(string firstName, string lastName)
    {
        FirstName = firstName;
        LastName = lastName;
    }

    #endregion

    #region Factories

    /// <summary>
    /// Método fábrica responsável por validar as regras de negócio e criar uma nova instância de <see cref="Name"/>.
    /// </summary>
    /// <param name="firstName">O primeiro nome do estudante. Deve respeitar os limites de tamanho definidos.</param>
    /// <param name="lastName">O sobrenome do estudante. Deve respeitar os limites de tamanho definidos.</param>
    /// <returns>Uma nova instância validada e imutável do objeto <see cref="Name"/>.</returns>
    /// <exception cref="InvalidFirstNameLengthException">Lançada quando o <paramref name="firstName"/> não atinge o tamanho mínimo ou ultrapassa o limite máximo de caracteres.</exception>
    /// <exception cref="InvalidLastNameLengthException">Lançada quando o <paramref name="lastName"/> não atinge o tamanho mínimo ou ultrapassa o limite máximo de caracteres.</exception>
    public static Name Create(string firstName, string lastName)
    {
        if (string.IsNullOrEmpty(firstName)
            || string.IsNullOrEmpty(lastName)
            || string.IsNullOrWhiteSpace(firstName)
            || string.IsNullOrWhiteSpace(lastName))
            throw new InvalidNameException("Name cannot be null or empty.");
        
        if (firstName.Length < MinLength)
            throw new InvalidFirstNameLengthException($"First name must be at least {MinLength} characters long.");

        if (firstName.Length > MaxLength)
            throw new InvalidFirstNameLengthException($"First name must be at most {MaxLength} characters long.");

        if (lastName.Length < MinLength)
            throw new InvalidLastNameLengthException($"Last name must be at least {MinLength} characters long.");

        if (lastName.Length > MaxLength)
            throw new InvalidLastNameLengthException($"Last name must be at most {MaxLength} characters long.");

        return new Name(firstName, lastName);
    }

    #endregion

    #region Properties

    public string FirstName { get; }
    public string LastName { get; }

    #endregion

    #region Operators

    /// <summary>
    /// Realiza a conversão implícita de um objeto <see cref="Name"/> para o tipo primitivo <see cref="string"/>.
    /// Permite que o objeto seja usado diretamente em locais que exigem texto, simplificando a leitura do código.
    /// </summary>
    /// <param name="name">A instância do objeto de valor <see cref="Name"/> que será convertida.</param>
    /// <returns>A representação em texto (string) do nome.</returns>
    public static implicit operator string(Name name) => name.ToString();

    #endregion

    #region Overrides

    /// <summary>
    /// Sobrescreve o método padrão para retornar a representação em texto deste objeto.
    /// Junta o primeiro nome e o sobrenome separados por um espaço.
    /// </summary>
    /// <returns>Uma string formatada contendo o nome completo do estudante (exemplo: "João Silva").</returns>
    public override string ToString() => $"{FirstName} {LastName}";

    #endregion
}