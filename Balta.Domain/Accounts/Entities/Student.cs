using Balta.Domain.Accounts.ValueObjects;
using Balta.Domain.Shared.Abstractions;
using Balta.Domain.Shared.Entities;

namespace Balta.Domain.Accounts.Entities;

/// <summary>
/// Representa a entidade principal (Aggregate Root) de um Estudante no domínio.
/// </summary>
/// <remarks>
/// Detalhes de arquitetura (DDD):
/// <list type="bullet">
/// <item>sealed: A classe é selada para evitar heranças indevidas, protegendo a integridade das regras de negócio desta raiz de agregação.</item>
/// <item>Composição: A entidade não gerencia regras de e-mail ou nome diretamente; ela delega essa responsabilidade para seus Objetos de Valor (Value Objects).</item>
/// <item>Encapsulamento: Construtores privados forçam o uso dos métodos fábricas (Create), garantindo que o estudante nunca nasça em um estado inválido.</item>
/// </list>
/// </remarks>
public sealed class Student : Entity
{
    #region Constructors

    /// <summary>
    /// Inicializa um novo estudante recebendo dados primitivos. Constrói e valida os Objetos de Valor internamente.
    /// </summary>
    private Student(
        string firstName,
        string lastName,
        string email,
        IDateTimeProvider dateTimeProvider) : base(Guid.CreateVersion7())
    {
        Name = Name.Create(firstName, lastName);
        Email = Email.Create(email);
        Tracker = Tracker.Create(dateTimeProvider);
    }

    /// <summary>
    /// Inicializa um novo estudante recebendo Objetos de Valor previamente validados.
    /// </summary>
    private Student(
        Name name,
        Email email,
        IDateTimeProvider dateTimeProvider) : base(Guid.CreateVersion7())
    {
        Name = name;
        Email = email;
        Tracker = Tracker.Create(dateTimeProvider);
    }

    #endregion

    #region Factories

    /// <summary>
    /// Método fábrica para criar um estudante a partir de Objetos de Valor já instanciados.
    /// </summary>
    /// <param name="name">O objeto de valor contendo o nome validado do estudante.</param>
    /// <param name="email">O objeto de valor contendo o e-mail validado do estudante.</param>
    /// <param name="dateTimeProvider">O provedor de tempo para sincronizar a auditoria de criação do objeto.</param>
    /// <returns>Uma nova entidade Student perfeitamente válida.</returns>
    public static Student Create(
        Name name,
        Email email,
        IDateTimeProvider dateTimeProvider)
        => new Student(name, email, dateTimeProvider);

    /// <summary>
    /// Método fábrica para criar um estudante a partir de tipos primitivos (textos).
    /// </summary>
    /// <param name="firstName">O primeiro nome do estudante.</param>
    /// <param name="lastName">O sobrenome do estudante.</param>
    /// <param name="email">O endereço de e-mail em formato de texto.</param>
    /// <param name="dateTimeProvider">O provedor de tempo para auditoria (Tracker).</param>
    /// <returns>Uma nova entidade Student perfeitamente válida.</returns>
    public static Student Create(
        string firstName,
        string lastName,
        string email,
        IDateTimeProvider dateTimeProvider)
        => new Student(firstName, lastName, email, dateTimeProvider);

    #endregion

    #region Properties

    /// <summary>
    /// Obtém o objeto de valor que representa o nome completo e validado do estudante.
    /// </summary>
    public Name Name { get; }

    /// <summary>
    /// Obtém o objeto de valor que representa o endereço de e-mail validado do estudante.
    /// </summary>
    public Email Email { get; }

    /// <summary>
    /// Obtém as informações de auditoria (data de criação e última atualização) desta entidade.
    /// </summary>
    public Tracker Tracker { get; }

    #endregion

    #region Overrides

    /// <summary>
    /// Retorna a representação em texto do estudante, delegando a formatação para o Objeto de Valor Name.
    /// </summary>
    public override string ToString()
        => Name;

    #endregion
}