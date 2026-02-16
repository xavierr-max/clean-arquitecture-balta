using System.Text.RegularExpressions;
using Balta.Domain.Accounts.ValueObjects.Exceptions;
using Balta.Domain.Shared.ValueObjects;

namespace Balta.Domain.Accounts.ValueObjects;

public sealed partial record Email : ValueObject
{
    #region Constants

    /// <summary>
    /// Define a Expressão Regular (Regex) padrão utilizada para validar o formato estrutural dos endereços de e-mail.
    /// </summary>
    /// <remarks>
    /// Detalhes de implementação:
    /// <list type="bullet">
    /// <item>private const: Cria um valor fixo e imutável que fica escondido, protegendo a regra de validação para que não seja alterada por outras classes.</item>
    /// <item>String Literal (@): Permite que a expressão regular seja escrita de forma limpa, sem que o C# confunda as barras invertidas (\) com comandos de escape de texto.</item>
    /// <item>Pattern: A regra de texto exige a presença de um nome de usuário, um símbolo de arroba (@), um domínio e um sufixo (como .com).</item>
    /// </list>
    /// </remarks>
    private const string Pattern = @"^\w+([-+.\']\w+)*@\w+([-.]\w+)*\.\w+([-.]\w+)*$";
    public const int MinLength = 6;
    public const int MaxLength = 160;
    
    #endregion

    #region Contructors

    private Email(string address)
    {
        Address = address;
    }

    #endregion

    #region Factories

    /// <summary>
    /// Método fábrica público responsável por sanitizar, validar e criar uma nova instância do objeto de valor Email.
    /// </summary>
    /// <remarks>
    /// Detalhes de implementação:
    /// <list type="bullet">
    /// <item>public static: Acesso liberado para que outras camadas do sistema possam solicitar a criação de um e-mail validado.</item>
    /// <item>Sanitização (Trim/ToLower): Remove espaços em branco das extremidades e converte o texto para minúsculo ANTES de validar a expressão regular. Isso evita rejeitar e-mails por erros de digitação simples do usuário.</item>
    /// <item>Fail-fast (Falha rápida): Valida primeiro se o texto existe e, logo em seguida, se o formato é válido. Caso qualquer regra seja quebrada, o fluxo é interrompido imediatamente pelas exceções.</item>
    /// </list>
    /// </remarks>
    /// <param name="address">O endereço de e-mail bruto fornecido pelo usuário.</param>
    /// <returns>Uma instância do objeto Email sanitizada (minúscula e sem espaços) e validada.</returns>
    /// <exception cref="InvalidEmailLengthException">Lançada se o endereço for nulo, vazio ou contiver apenas espaços em branco.</exception>
    /// <exception cref="InvalidEmailException">Lançada se o formato do e-mail não corresponder ao padrão mundial (ex: falta do @ ou do domínio).</exception>
    public static Email Create(string address)
    {
        if (string.IsNullOrEmpty(address) || string.IsNullOrWhiteSpace(address))
            throw new InvalidEmailLengthException("Email cannot be null or empty");

        address = address.Trim();
        address = address.ToLower();

        if (!EmailRegex().IsMatch(address))
            throw new InvalidEmailException("Invalid email address");

        return new Email(address);
    }

    #endregion

    #region Properties

    public string Address { get; }

    #endregion

    #region Source Generators

    /// <summary>
    /// Método gerador de Expressão Regular (Regex) otimizado para validar o formato do e-mail.
    /// </summary>
    /// <remarks>
    /// Detalhes de implementação:
    /// <list type="bullet">
    /// <item>[GeneratedRegex(Pattern)]: Recurso moderno do .NET que compila a expressão regular em tempo de compilação, melhorando drasticamente a performance e economizando memória.</item>
    /// <item>private static: Garante que a regra seja criada apenas uma vez na memória e permaneça escondida dentro deste Objeto de Valor.</item>
    /// <item>partial: Indica que o próprio compilador do C# vai gerar automaticamente a lógica interna deste método nos bastidores.</item>
    /// </list>
    /// </remarks>
    /// <returns>Uma instância otimizada de Regex pronta para comparar textos contra o padrão definido.</returns>
    [GeneratedRegex(Pattern)]
    private static partial Regex EmailRegex();

    #endregion
}