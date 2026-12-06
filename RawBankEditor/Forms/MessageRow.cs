using RawBankEditor.Entities;
using ToolsCore.Forms.Problems;

namespace RawBankEditor.Forms;

/// <summary>
/// Riadok panela Problemy.
/// </summary>
/// <param name="source">sprava o banke</param>
internal sealed class MessageRow(IRawBankMessage source) : IProblemRow
{
    /// <summary>Sprava o banke.</summary>
    public IRawBankMessage Source { get; } = source;

    /// <inheritdoc />
    public ProblemSeverity Severity => Source.Type switch
    {
        MessageType.Error => ProblemSeverity.Error,
        MessageType.Warning => ProblemSeverity.Warning,
        _ => ProblemSeverity.Info
    };

    /// <inheritdoc />
    /// <remarks>Kontrola banky vytvara nove spravy - rovnaka sa spozna podla druhu, kodu, textu a cesty.</remarks>
    public object Key { get; } = (source.GetType(), source.Code, source.Message, source.Path);

    /// <inheritdoc />
    public string Code => Source.Code;

    /// <inheritdoc />
    public string Description => Source.Message;

    /// <inheritdoc />
    public string Solution => Source.ResolveMessage;

    /// <inheritdoc />
    /// <remarks>Cesta k suboru alebo priecinku vzhladom na priecinok banky.</remarks>
    public string Location => Source.Path;
}
