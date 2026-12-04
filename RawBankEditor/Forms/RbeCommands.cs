using RawBankEditor.Properties;
using ToolsCore.Commands;

namespace RawBankEditor.Forms;

/// <summary>
/// Prikazy hlavneho okna s predvolenymi klavesovymi skratkami. Identifikator je nazov prvku skratky v config.xml -
/// nesmie sa menit, inak by sa stratili skratky nastavene pouzivatelom.
/// </summary>
internal static class RbeCommands
{
    public static CommandInfo Open => new("Open", Resources.Cmd_Open, Shortcut.CtrlO);
    public static CommandInfo Save => new("Save", Resources.Cmd_Save, Shortcut.CtrlS);
    public static CommandInfo SaveAll => new("SaveAll", Resources.Cmd_SaveAll, Shortcut.CtrlShiftS);
    public static CommandInfo Undo => new("Undo", Resources.Cmd_Undo, Shortcut.CtrlZ);
    public static CommandInfo Redo => new("Redo", Resources.Cmd_Redo, Shortcut.CtrlY);
    public static CommandInfo AddSound => new("AddSound", Resources.Cmd_AddSound, Shortcut.Ins);
    public static CommandInfo DeleteSounds => new("DeleteSounds", Resources.Cmd_DeleteSounds, Shortcut.Del);
    public static CommandInfo MoveSounds => new("MoveSounds", Resources.Cmd_MoveSounds, Shortcut.CtrlM);
    public static CommandInfo RewriteMode => new("RewriteMode", Resources.Cmd_RewriteMode, Shortcut.F1);
    public static CommandInfo WrapTextSoundCol => new("WrapTextSoundCol", Resources.Cmd_WrapTextSoundCol, Shortcut.F3);
    public static CommandInfo GoBack => new("GoBack", Resources.Cmd_GoBack, Shortcut.AltLeftArrow);
    public static CommandInfo GoForward => new("GoForward", Resources.Cmd_GoForward, Shortcut.AltRightArrow);
    public static CommandInfo Search => new("Search", Resources.Cmd_Search, Shortcut.CtrlF);
    public static CommandInfo ShowGroups => new("ShowGroups", Resources.Cmd_ShowGroups, Shortcut.None);
    public static CommandInfo ShowExplorer => new("ShowExplorer", Resources.Cmd_ShowExplorer, Shortcut.None);
    public static CommandInfo ShowErrors => new("ShowErrors", Resources.Cmd_ShowErrors, Shortcut.None);
    public static CommandInfo ResetLayout => new("ResetLayout", Resources.Cmd_ResetLayout, Shortcut.None);
    public static CommandInfo AddLanguage => new("AddLang", Resources.Cmd_AddLanguage, Shortcut.None);
    public static CommandInfo EditLanguage => new("EditLang", Resources.Cmd_EditLanguage, Shortcut.None);
    public static CommandInfo DeleteLanguage => new("DeleteLang", Resources.Cmd_DeleteLanguage, Shortcut.None);
    public static CommandInfo AppSettings => new("AppSettings", Resources.Cmd_AppSettings, Shortcut.CtrlShiftN);
    public static CommandInfo HighlightProblem => new("HighlightProblem", Resources.Cmd_HighlightProblem, Shortcut.F10, Resources.Cmd_Group_Errors);
    public static CommandInfo ResolveProblem => new("ResolveProblem", Resources.Cmd_ResolveProblem, Shortcut.AltF10, Resources.Cmd_Group_Errors);
    public static CommandInfo AdjustSounds => new("AdjustSounds", Resources.Cmd_AdjustSounds, Shortcut.None);
    public static CommandInfo GenerateSounds => new("GenerateSounds", Resources.Cmd_GenerateSounds, Shortcut.CtrlG);
    public static CommandInfo GenerateGroup => new("GenerateGroup", Resources.Cmd_GenerateGroup, Shortcut.None, Resources.Cmd_Group_Groups);
    public static CommandInfo GenerateLanguage => new("GenerateLanguage", Resources.Cmd_GenerateLanguage, Shortcut.None);
    public static CommandInfo GenerateMissing => new("GenerateMissing", Resources.Cmd_GenerateMissing, Shortcut.None);
    public static CommandInfo VoiceProfile => new("VoiceProfile", Resources.Cmd_VoiceProfile, Shortcut.None);
    public static CommandInfo StopPlayback => new("StopPlayback", Resources.Cmd_StopPlayback, Shortcut.None);
    public static CommandInfo PlaySequence => new("PlaySequence", Resources.Cmd_PlaySequence, Shortcut.None);
    public static CommandInfo ChangeVoice => new("ChangeVoice", Resources.Cmd_ChangeVoice, Shortcut.None);
    public static CommandInfo IsolateSounds => new("IsolateSounds", Resources.Cmd_IsolateSounds, Shortcut.None);
    public static CommandInfo TranscribeSounds => new("TranscribeSounds", Resources.Cmd_TranscribeSounds, Shortcut.None);
    public static CommandInfo Voices => new("Voices", Resources.Cmd_Voices, Shortcut.None);
    public static CommandInfo Prosody => new("Prosody", Resources.Cmd_Prosody, Shortcut.None);
    public static CommandInfo Pronunciation => new("Pronunciation", Resources.Cmd_Pronunciation, Shortcut.None);

    // prikazy bez predvolenej skratky; v prieskumniku a zozname skupin navyse platia pevne klavesy (F2, F5, Del, PageUp/PageDown)
    public static CommandInfo ConvertSoundsToEwa => new("ConvertSoundsToEwa", Resources.Cmd_ConvertSoundsToEwa, Shortcut.None);
    public static CommandInfo ConvertSoundsToWav => new("ConvertSoundsToWav", Resources.Cmd_ConvertSoundsToWav, Shortcut.None);
    public static CommandInfo ConvertLanguageToEwa => new("ConvertLanguageToEwa", Resources.Cmd_ConvertLanguageToEwa, Shortcut.None);
    public static CommandInfo ConvertLanguageToWav => new("ConvertLanguageToWav", Resources.Cmd_ConvertLanguageToWav, Shortcut.None);
    public static CommandInfo ImportSounds => new("ImportSounds", Resources.Cmd_ImportSounds, Shortcut.None);
    public static CommandInfo ExportIniss2 => new("ExportIniss2", Resources.Cmd_ExportIniss2, Shortcut.None);
    public static CommandInfo SetDefaultLanguage => new("SetDefaultLanguage", Resources.Cmd_SetDefaultLanguage, Shortcut.None);
    public static CommandInfo CheckRecordings => new("CheckRecordings", Resources.Cmd_CheckRecordings, Shortcut.None);
    public static CommandInfo AddGroup => new("AddGroup", Resources.Cmd_AddGroup, Shortcut.None, Resources.Cmd_Group_Groups);
    public static CommandInfo EditGroup => new("EditGroup", Resources.Cmd_EditGroup, Shortcut.None, Resources.Cmd_Group_Groups);
    public static CommandInfo DeleteGroup => new("DeleteGroup", Resources.Cmd_DeleteGroup, Shortcut.None, Resources.Cmd_Group_Groups);
    public static CommandInfo ConvertGroupToEwa => new("ConvertGroupToEwa", Resources.Cmd_ConvertGroupToEwa, Shortcut.None, Resources.Cmd_Group_Groups);
    public static CommandInfo ConvertGroupToWav => new("ConvertGroupToWav", Resources.Cmd_ConvertGroupToWav, Shortcut.None, Resources.Cmd_Group_Groups);
    public static CommandInfo OpenInExplorer => new("OpenInExplorer", Resources.Cmd_OpenInExplorer, Shortcut.None, Resources.Cmd_Group_Explorer);
    public static CommandInfo PlayFile => new("PlayFile", Resources.Cmd_PlayFile, Shortcut.None, Resources.Cmd_Group_Explorer);
    public static CommandInfo RenameFile => new("RenameFile", Resources.Cmd_RenameFile, Shortcut.None, Resources.Cmd_Group_Explorer);
    public static CommandInfo DeleteFile => new("DeleteFile", Resources.Cmd_DeleteFile, Shortcut.None, Resources.Cmd_Group_Explorer);
    public static CommandInfo ConvertFilesToEwa => new("ConvertFilesToEwa", Resources.Cmd_ConvertFilesToEwa, Shortcut.None, Resources.Cmd_Group_Explorer);
    public static CommandInfo ConvertFilesToWav => new("ConvertFilesToWav", Resources.Cmd_ConvertFilesToWav, Shortcut.None, Resources.Cmd_Group_Explorer);
    public static CommandInfo GenerateMissingFromErrors =>
        new("GenerateMissingFromErrors", Resources.Cmd_GenerateMissingFromErrors, Shortcut.None, Resources.Cmd_Group_Errors);

    // ponuka Pomocnik: spolocne prikazy s textami z ToolsCore, O programe s textom polozky tohto programu
    public static CommandInfo InfoApp => HelpCommands.InfoApp with { Text = Resources.Cmd_InfoApp };
    public static CommandInfo Updates => new("Updates", Resources.Cmd_Updates, Shortcut.None);
    public static CommandInfo CheckUpdates => HelpCommands.CheckUpdates;
    public static CommandInfo ShowLogs => HelpCommands.ShowLogs;
    public static CommandInfo ReportBug => HelpCommands.ReportBug;
    public static CommandInfo SuggestFeature => HelpCommands.SuggestFeature;

    /// <summary>
    /// Vsetky prikazy hlavneho okna pre nastavenia skratiek (strom ich zoradi podla ponuky okna).
    /// </summary>
    public static IReadOnlyList<CommandInfo> All =>
    [
        Open, Save, SaveAll, Undo, Redo, AddSound, DeleteSounds, MoveSounds, RewriteMode, WrapTextSoundCol,
        GoBack, GoForward, Search, ShowGroups, ShowExplorer, ShowErrors, ResetLayout, AddLanguage, EditLanguage, DeleteLanguage, AppSettings, HighlightProblem, ResolveProblem,
        AdjustSounds, GenerateSounds, GenerateGroup, GenerateLanguage, GenerateMissing, ChangeVoice, IsolateSounds, TranscribeSounds, VoiceProfile, Voices, Prosody, Pronunciation, PlaySequence, StopPlayback,
        ConvertSoundsToEwa, ConvertSoundsToWav, ConvertLanguageToEwa, ConvertLanguageToWav, ImportSounds, ExportIniss2, SetDefaultLanguage, CheckRecordings,
        AddGroup, EditGroup, DeleteGroup, ConvertGroupToEwa, ConvertGroupToWav, OpenInExplorer, PlayFile, RenameFile, DeleteFile,
        ConvertFilesToEwa, ConvertFilesToWav, GenerateMissingFromErrors, InfoApp, Updates, CheckUpdates, ShowLogs, ReportBug, SuggestFeature
    ];
}
