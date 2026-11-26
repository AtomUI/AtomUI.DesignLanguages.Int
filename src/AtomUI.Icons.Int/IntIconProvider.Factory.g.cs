// This code is auto generated. Do not modify.
using System;
using System.Diagnostics.CodeAnalysis;
using AtomUI.Controls;

namespace AtomUI.Icons.Int;

public partial class IntIconProvider
{
    private const int IconFactoryIconCount = 58;
    private const int IconFactoryChunkSize = 64;

    private static int GetIconIndex(IntIconKind kind)
    {
        var index = (int)kind - 1;
        if ((uint)index >= IconFactoryIconCount)
        {
            throw new InvalidOperationException($"Icon kind {kind} does not exist");
        }

        return index;
    }

    [UnconditionalSuppressMessage("Trimming", "IL2063",
        Justification = "Every switch arm returns typeof(...) for a generated icon class with a public parameterless constructor.")]
    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
    private static Type GetIconType(IntIconKind kind)
    {
        var index = GetIconIndex(kind);
        return GetIconTypeChunk(index / IconFactoryChunkSize, kind);
    }

    [UnconditionalSuppressMessage("Trimming", "IL2063",
        Justification = "Every switch arm returns typeof(...) for a generated icon class with a public parameterless constructor.")]
    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
    private static Type GetIconTypeChunk(int chunkIndex, IntIconKind kind)
    {
        return chunkIndex switch
        {
            0 => GetIconTypeChunk0(kind),
            _ => throw new ArgumentOutOfRangeException(nameof(chunkIndex))
        };
    }

    private static Icon CreateIcon(IntIconKind kind)
    {
        var index = GetIconIndex(kind);
        return CreateIconChunk(index / IconFactoryChunkSize, kind);
    }

    private static Icon CreateIconChunk(int chunkIndex, IntIconKind kind)
    {
        return chunkIndex switch
        {
            0 => CreateIconChunk0(kind),
            _ => throw new ArgumentOutOfRangeException(nameof(chunkIndex))
        };
    }

    [UnconditionalSuppressMessage("Trimming", "IL2063",
        Justification = "Every switch arm returns typeof(...) for a generated icon class with a public parameterless constructor.")]
    [return: DynamicallyAccessedMembers(DynamicallyAccessedMemberTypes.PublicParameterlessConstructor)]
    private static Type GetIconTypeChunk0(IntIconKind kind)
    {
        switch (kind)
        {
            case IntIconKind.DatabaseDataSourceFilled: return typeof(DatabaseDataSourceFilled);
            case IntIconKind.DatabaseTableFilled: return typeof(DatabaseTableFilled);
            case IntIconKind.DatabaseDataSourceOutlined: return typeof(DatabaseDataSourceOutlined);
            case IntIconKind.DatabaseTableOutlined: return typeof(DatabaseTableOutlined);
            case IntIconKind.EditorCodeFilled: return typeof(EditorCodeFilled);
            case IntIconKind.EditorInspectionFilled: return typeof(EditorInspectionFilled);
            case IntIconKind.EditorSplitVerticalFilled: return typeof(EditorSplitVerticalFilled);
            case IntIconKind.EditorCodeOutlined: return typeof(EditorCodeOutlined);
            case IntIconKind.EditorInspectionOutlined: return typeof(EditorInspectionOutlined);
            case IntIconKind.EditorSplitVerticalOutlined: return typeof(EditorSplitVerticalOutlined);
            case IntIconKind.FilesAndNodesFileTextFilled: return typeof(FilesAndNodesFileTextFilled);
            case IntIconKind.FilesAndNodesFolderFilled: return typeof(FilesAndNodesFolderFilled);
            case IntIconKind.FilesAndNodesModuleFilled: return typeof(FilesAndNodesModuleFilled);
            case IntIconKind.FilesAndNodesFileTextOutlined: return typeof(FilesAndNodesFileTextOutlined);
            case IntIconKind.FilesAndNodesFolderOutlined: return typeof(FilesAndNodesFolderOutlined);
            case IntIconKind.FilesAndNodesModuleOutlined: return typeof(FilesAndNodesModuleOutlined);
            case IntIconKind.GeneralAddFilled: return typeof(GeneralAddFilled);
            case IntIconKind.GeneralCloseFilled: return typeof(GeneralCloseFilled);
            case IntIconKind.GeneralFilterFilled: return typeof(GeneralFilterFilled);
            case IntIconKind.GeneralRefreshFilled: return typeof(GeneralRefreshFilled);
            case IntIconKind.GeneralSearchFilled: return typeof(GeneralSearchFilled);
            case IntIconKind.GeneralSettingsFilled: return typeof(GeneralSettingsFilled);
            case IntIconKind.GeneralAddOutlined: return typeof(GeneralAddOutlined);
            case IntIconKind.GeneralCloseOutlined: return typeof(GeneralCloseOutlined);
            case IntIconKind.GeneralFilterOutlined: return typeof(GeneralFilterOutlined);
            case IntIconKind.GeneralRefreshOutlined: return typeof(GeneralRefreshOutlined);
            case IntIconKind.GeneralSearchOutlined: return typeof(GeneralSearchOutlined);
            case IntIconKind.GeneralSettingsOutlined: return typeof(GeneralSettingsOutlined);
            case IntIconKind.IdesDevToolsFilled: return typeof(IdesDevToolsFilled);
            case IntIconKind.IdesSelectorCssFilled: return typeof(IdesSelectorCssFilled);
            case IntIconKind.IdesDevToolsOutlined: return typeof(IdesDevToolsOutlined);
            case IntIconKind.IdesSelectorCssOutlined: return typeof(IdesSelectorCssOutlined);
            case IntIconKind.LearnCheckpointFilled: return typeof(LearnCheckpointFilled);
            case IntIconKind.LearnLessonFilled: return typeof(LearnLessonFilled);
            case IntIconKind.LearnCheckpointOutlined: return typeof(LearnCheckpointOutlined);
            case IntIconKind.LearnLessonOutlined: return typeof(LearnLessonOutlined);
            case IntIconKind.PluginsEndpointFilled: return typeof(PluginsEndpointFilled);
            case IntIconKind.PluginsPluginFilled: return typeof(PluginsPluginFilled);
            case IntIconKind.PluginsEndpointOutlined: return typeof(PluginsEndpointOutlined);
            case IntIconKind.PluginsPluginOutlined: return typeof(PluginsPluginOutlined);
            case IntIconKind.RunDebugTerminalBuildBuildFilled: return typeof(RunDebugTerminalBuildBuildFilled);
            case IntIconKind.RunDebugTerminalBuildDebugFilled: return typeof(RunDebugTerminalBuildDebugFilled);
            case IntIconKind.RunDebugTerminalBuildRunFilled: return typeof(RunDebugTerminalBuildRunFilled);
            case IntIconKind.RunDebugTerminalBuildTerminalFilled: return typeof(RunDebugTerminalBuildTerminalFilled);
            case IntIconKind.RunDebugTerminalBuildBuildOutlined: return typeof(RunDebugTerminalBuildBuildOutlined);
            case IntIconKind.RunDebugTerminalBuildDebugOutlined: return typeof(RunDebugTerminalBuildDebugOutlined);
            case IntIconKind.RunDebugTerminalBuildRunOutlined: return typeof(RunDebugTerminalBuildRunOutlined);
            case IntIconKind.RunDebugTerminalBuildTerminalOutlined: return typeof(RunDebugTerminalBuildTerminalOutlined);
            case IntIconKind.SystemAndMiscInfoFilled: return typeof(SystemAndMiscInfoFilled);
            case IntIconKind.SystemAndMiscWindowFilled: return typeof(SystemAndMiscWindowFilled);
            case IntIconKind.SystemAndMiscInfoOutlined: return typeof(SystemAndMiscInfoOutlined);
            case IntIconKind.SystemAndMiscWindowOutlined: return typeof(SystemAndMiscWindowOutlined);
            case IntIconKind.VcsBranchFilled: return typeof(VcsBranchFilled);
            case IntIconKind.VcsCommitFilled: return typeof(VcsCommitFilled);
            case IntIconKind.VcsDiffFilled: return typeof(VcsDiffFilled);
            case IntIconKind.VcsBranchOutlined: return typeof(VcsBranchOutlined);
            case IntIconKind.VcsCommitOutlined: return typeof(VcsCommitOutlined);
            case IntIconKind.VcsDiffOutlined: return typeof(VcsDiffOutlined);
            default: throw new InvalidOperationException($"Icon kind {kind} does not exist");
        }
    }

    private static Icon CreateIconChunk0(IntIconKind kind)
    {
        return kind switch
        {
            IntIconKind.DatabaseDataSourceFilled => new DatabaseDataSourceFilled(),
            IntIconKind.DatabaseTableFilled => new DatabaseTableFilled(),
            IntIconKind.DatabaseDataSourceOutlined => new DatabaseDataSourceOutlined(),
            IntIconKind.DatabaseTableOutlined => new DatabaseTableOutlined(),
            IntIconKind.EditorCodeFilled => new EditorCodeFilled(),
            IntIconKind.EditorInspectionFilled => new EditorInspectionFilled(),
            IntIconKind.EditorSplitVerticalFilled => new EditorSplitVerticalFilled(),
            IntIconKind.EditorCodeOutlined => new EditorCodeOutlined(),
            IntIconKind.EditorInspectionOutlined => new EditorInspectionOutlined(),
            IntIconKind.EditorSplitVerticalOutlined => new EditorSplitVerticalOutlined(),
            IntIconKind.FilesAndNodesFileTextFilled => new FilesAndNodesFileTextFilled(),
            IntIconKind.FilesAndNodesFolderFilled => new FilesAndNodesFolderFilled(),
            IntIconKind.FilesAndNodesModuleFilled => new FilesAndNodesModuleFilled(),
            IntIconKind.FilesAndNodesFileTextOutlined => new FilesAndNodesFileTextOutlined(),
            IntIconKind.FilesAndNodesFolderOutlined => new FilesAndNodesFolderOutlined(),
            IntIconKind.FilesAndNodesModuleOutlined => new FilesAndNodesModuleOutlined(),
            IntIconKind.GeneralAddFilled => new GeneralAddFilled(),
            IntIconKind.GeneralCloseFilled => new GeneralCloseFilled(),
            IntIconKind.GeneralFilterFilled => new GeneralFilterFilled(),
            IntIconKind.GeneralRefreshFilled => new GeneralRefreshFilled(),
            IntIconKind.GeneralSearchFilled => new GeneralSearchFilled(),
            IntIconKind.GeneralSettingsFilled => new GeneralSettingsFilled(),
            IntIconKind.GeneralAddOutlined => new GeneralAddOutlined(),
            IntIconKind.GeneralCloseOutlined => new GeneralCloseOutlined(),
            IntIconKind.GeneralFilterOutlined => new GeneralFilterOutlined(),
            IntIconKind.GeneralRefreshOutlined => new GeneralRefreshOutlined(),
            IntIconKind.GeneralSearchOutlined => new GeneralSearchOutlined(),
            IntIconKind.GeneralSettingsOutlined => new GeneralSettingsOutlined(),
            IntIconKind.IdesDevToolsFilled => new IdesDevToolsFilled(),
            IntIconKind.IdesSelectorCssFilled => new IdesSelectorCssFilled(),
            IntIconKind.IdesDevToolsOutlined => new IdesDevToolsOutlined(),
            IntIconKind.IdesSelectorCssOutlined => new IdesSelectorCssOutlined(),
            IntIconKind.LearnCheckpointFilled => new LearnCheckpointFilled(),
            IntIconKind.LearnLessonFilled => new LearnLessonFilled(),
            IntIconKind.LearnCheckpointOutlined => new LearnCheckpointOutlined(),
            IntIconKind.LearnLessonOutlined => new LearnLessonOutlined(),
            IntIconKind.PluginsEndpointFilled => new PluginsEndpointFilled(),
            IntIconKind.PluginsPluginFilled => new PluginsPluginFilled(),
            IntIconKind.PluginsEndpointOutlined => new PluginsEndpointOutlined(),
            IntIconKind.PluginsPluginOutlined => new PluginsPluginOutlined(),
            IntIconKind.RunDebugTerminalBuildBuildFilled => new RunDebugTerminalBuildBuildFilled(),
            IntIconKind.RunDebugTerminalBuildDebugFilled => new RunDebugTerminalBuildDebugFilled(),
            IntIconKind.RunDebugTerminalBuildRunFilled => new RunDebugTerminalBuildRunFilled(),
            IntIconKind.RunDebugTerminalBuildTerminalFilled => new RunDebugTerminalBuildTerminalFilled(),
            IntIconKind.RunDebugTerminalBuildBuildOutlined => new RunDebugTerminalBuildBuildOutlined(),
            IntIconKind.RunDebugTerminalBuildDebugOutlined => new RunDebugTerminalBuildDebugOutlined(),
            IntIconKind.RunDebugTerminalBuildRunOutlined => new RunDebugTerminalBuildRunOutlined(),
            IntIconKind.RunDebugTerminalBuildTerminalOutlined => new RunDebugTerminalBuildTerminalOutlined(),
            IntIconKind.SystemAndMiscInfoFilled => new SystemAndMiscInfoFilled(),
            IntIconKind.SystemAndMiscWindowFilled => new SystemAndMiscWindowFilled(),
            IntIconKind.SystemAndMiscInfoOutlined => new SystemAndMiscInfoOutlined(),
            IntIconKind.SystemAndMiscWindowOutlined => new SystemAndMiscWindowOutlined(),
            IntIconKind.VcsBranchFilled => new VcsBranchFilled(),
            IntIconKind.VcsCommitFilled => new VcsCommitFilled(),
            IntIconKind.VcsDiffFilled => new VcsDiffFilled(),
            IntIconKind.VcsBranchOutlined => new VcsBranchOutlined(),
            IntIconKind.VcsCommitOutlined => new VcsCommitOutlined(),
            IntIconKind.VcsDiffOutlined => new VcsDiffOutlined(),
            _ => throw new InvalidOperationException($"Icon kind {kind} does not exist")
        };
    }
}
