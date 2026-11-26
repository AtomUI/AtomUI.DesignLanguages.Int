// This code is auto generated. Do not modify.
using System;
using System.Collections;
using System.Collections.Generic;
using AtomUI.Controls;

namespace AtomUI.Icons.Int;

public readonly record struct IntIconInfo(
    string Name,
    IconThemeType ThemeType,
    IntIconKind Kind,
    Type IconType,
    Func<Icon> Creator);

public static class IntIconCatalog
{
    private const int IconCount = 58;
    private const int IconChunkSize = 64;

    private static readonly Lazy<IntIconInfo[]> IconChunk0 = new(CreateIconChunk0);

    private static readonly IReadOnlyList<IntIconInfo> Icons = new IconCatalogList();

    public static IReadOnlyList<IntIconInfo> GetIcons()
    {
        return Icons;
    }

    private sealed class IconCatalogList : IReadOnlyList<IntIconInfo>
    {
        public int Count => IconCount;

        public IntIconInfo this[int index]
        {
            get
            {
                if ((uint)index >= IconCount)
                {
                    throw new ArgumentOutOfRangeException(nameof(index));
                }

                return GetIconChunk(index / IconChunkSize)[index % IconChunkSize];
            }
        }

        public IEnumerator<IntIconInfo> GetEnumerator()
        {
            for (var i = 0; i < Count; i++)
            {
                yield return this[i];
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    private static IntIconInfo[] GetIconChunk(int chunkIndex)
    {
        return chunkIndex switch
        {
            0 => IconChunk0.Value,
            _ => throw new ArgumentOutOfRangeException(nameof(chunkIndex))
        };
    }

    private static IntIconInfo[] CreateIconChunk0()
    {
        return [
            new("DatabaseDataSourceFilled", IconThemeType.Filled, IntIconKind.DatabaseDataSourceFilled, typeof(DatabaseDataSourceFilled), static () => new DatabaseDataSourceFilled()),
            new("DatabaseTableFilled", IconThemeType.Filled, IntIconKind.DatabaseTableFilled, typeof(DatabaseTableFilled), static () => new DatabaseTableFilled()),
            new("DatabaseDataSourceOutlined", IconThemeType.Outlined, IntIconKind.DatabaseDataSourceOutlined, typeof(DatabaseDataSourceOutlined), static () => new DatabaseDataSourceOutlined()),
            new("DatabaseTableOutlined", IconThemeType.Outlined, IntIconKind.DatabaseTableOutlined, typeof(DatabaseTableOutlined), static () => new DatabaseTableOutlined()),
            new("EditorCodeFilled", IconThemeType.Filled, IntIconKind.EditorCodeFilled, typeof(EditorCodeFilled), static () => new EditorCodeFilled()),
            new("EditorInspectionFilled", IconThemeType.Filled, IntIconKind.EditorInspectionFilled, typeof(EditorInspectionFilled), static () => new EditorInspectionFilled()),
            new("EditorSplitVerticalFilled", IconThemeType.Filled, IntIconKind.EditorSplitVerticalFilled, typeof(EditorSplitVerticalFilled), static () => new EditorSplitVerticalFilled()),
            new("EditorCodeOutlined", IconThemeType.Outlined, IntIconKind.EditorCodeOutlined, typeof(EditorCodeOutlined), static () => new EditorCodeOutlined()),
            new("EditorInspectionOutlined", IconThemeType.Outlined, IntIconKind.EditorInspectionOutlined, typeof(EditorInspectionOutlined), static () => new EditorInspectionOutlined()),
            new("EditorSplitVerticalOutlined", IconThemeType.Outlined, IntIconKind.EditorSplitVerticalOutlined, typeof(EditorSplitVerticalOutlined), static () => new EditorSplitVerticalOutlined()),
            new("FilesAndNodesFileTextFilled", IconThemeType.Filled, IntIconKind.FilesAndNodesFileTextFilled, typeof(FilesAndNodesFileTextFilled), static () => new FilesAndNodesFileTextFilled()),
            new("FilesAndNodesFolderFilled", IconThemeType.Filled, IntIconKind.FilesAndNodesFolderFilled, typeof(FilesAndNodesFolderFilled), static () => new FilesAndNodesFolderFilled()),
            new("FilesAndNodesModuleFilled", IconThemeType.Filled, IntIconKind.FilesAndNodesModuleFilled, typeof(FilesAndNodesModuleFilled), static () => new FilesAndNodesModuleFilled()),
            new("FilesAndNodesFileTextOutlined", IconThemeType.Outlined, IntIconKind.FilesAndNodesFileTextOutlined, typeof(FilesAndNodesFileTextOutlined), static () => new FilesAndNodesFileTextOutlined()),
            new("FilesAndNodesFolderOutlined", IconThemeType.Outlined, IntIconKind.FilesAndNodesFolderOutlined, typeof(FilesAndNodesFolderOutlined), static () => new FilesAndNodesFolderOutlined()),
            new("FilesAndNodesModuleOutlined", IconThemeType.Outlined, IntIconKind.FilesAndNodesModuleOutlined, typeof(FilesAndNodesModuleOutlined), static () => new FilesAndNodesModuleOutlined()),
            new("GeneralAddFilled", IconThemeType.Filled, IntIconKind.GeneralAddFilled, typeof(GeneralAddFilled), static () => new GeneralAddFilled()),
            new("GeneralCloseFilled", IconThemeType.Filled, IntIconKind.GeneralCloseFilled, typeof(GeneralCloseFilled), static () => new GeneralCloseFilled()),
            new("GeneralFilterFilled", IconThemeType.Filled, IntIconKind.GeneralFilterFilled, typeof(GeneralFilterFilled), static () => new GeneralFilterFilled()),
            new("GeneralRefreshFilled", IconThemeType.Filled, IntIconKind.GeneralRefreshFilled, typeof(GeneralRefreshFilled), static () => new GeneralRefreshFilled()),
            new("GeneralSearchFilled", IconThemeType.Filled, IntIconKind.GeneralSearchFilled, typeof(GeneralSearchFilled), static () => new GeneralSearchFilled()),
            new("GeneralSettingsFilled", IconThemeType.Filled, IntIconKind.GeneralSettingsFilled, typeof(GeneralSettingsFilled), static () => new GeneralSettingsFilled()),
            new("GeneralAddOutlined", IconThemeType.Outlined, IntIconKind.GeneralAddOutlined, typeof(GeneralAddOutlined), static () => new GeneralAddOutlined()),
            new("GeneralCloseOutlined", IconThemeType.Outlined, IntIconKind.GeneralCloseOutlined, typeof(GeneralCloseOutlined), static () => new GeneralCloseOutlined()),
            new("GeneralFilterOutlined", IconThemeType.Outlined, IntIconKind.GeneralFilterOutlined, typeof(GeneralFilterOutlined), static () => new GeneralFilterOutlined()),
            new("GeneralRefreshOutlined", IconThemeType.Outlined, IntIconKind.GeneralRefreshOutlined, typeof(GeneralRefreshOutlined), static () => new GeneralRefreshOutlined()),
            new("GeneralSearchOutlined", IconThemeType.Outlined, IntIconKind.GeneralSearchOutlined, typeof(GeneralSearchOutlined), static () => new GeneralSearchOutlined()),
            new("GeneralSettingsOutlined", IconThemeType.Outlined, IntIconKind.GeneralSettingsOutlined, typeof(GeneralSettingsOutlined), static () => new GeneralSettingsOutlined()),
            new("IdesDevToolsFilled", IconThemeType.Filled, IntIconKind.IdesDevToolsFilled, typeof(IdesDevToolsFilled), static () => new IdesDevToolsFilled()),
            new("IdesSelectorCssFilled", IconThemeType.Filled, IntIconKind.IdesSelectorCssFilled, typeof(IdesSelectorCssFilled), static () => new IdesSelectorCssFilled()),
            new("IdesDevToolsOutlined", IconThemeType.Outlined, IntIconKind.IdesDevToolsOutlined, typeof(IdesDevToolsOutlined), static () => new IdesDevToolsOutlined()),
            new("IdesSelectorCssOutlined", IconThemeType.Outlined, IntIconKind.IdesSelectorCssOutlined, typeof(IdesSelectorCssOutlined), static () => new IdesSelectorCssOutlined()),
            new("LearnCheckpointFilled", IconThemeType.Filled, IntIconKind.LearnCheckpointFilled, typeof(LearnCheckpointFilled), static () => new LearnCheckpointFilled()),
            new("LearnLessonFilled", IconThemeType.Filled, IntIconKind.LearnLessonFilled, typeof(LearnLessonFilled), static () => new LearnLessonFilled()),
            new("LearnCheckpointOutlined", IconThemeType.Outlined, IntIconKind.LearnCheckpointOutlined, typeof(LearnCheckpointOutlined), static () => new LearnCheckpointOutlined()),
            new("LearnLessonOutlined", IconThemeType.Outlined, IntIconKind.LearnLessonOutlined, typeof(LearnLessonOutlined), static () => new LearnLessonOutlined()),
            new("PluginsEndpointFilled", IconThemeType.Filled, IntIconKind.PluginsEndpointFilled, typeof(PluginsEndpointFilled), static () => new PluginsEndpointFilled()),
            new("PluginsPluginFilled", IconThemeType.Filled, IntIconKind.PluginsPluginFilled, typeof(PluginsPluginFilled), static () => new PluginsPluginFilled()),
            new("PluginsEndpointOutlined", IconThemeType.Outlined, IntIconKind.PluginsEndpointOutlined, typeof(PluginsEndpointOutlined), static () => new PluginsEndpointOutlined()),
            new("PluginsPluginOutlined", IconThemeType.Outlined, IntIconKind.PluginsPluginOutlined, typeof(PluginsPluginOutlined), static () => new PluginsPluginOutlined()),
            new("RunDebugTerminalBuildBuildFilled", IconThemeType.Filled, IntIconKind.RunDebugTerminalBuildBuildFilled, typeof(RunDebugTerminalBuildBuildFilled), static () => new RunDebugTerminalBuildBuildFilled()),
            new("RunDebugTerminalBuildDebugFilled", IconThemeType.Filled, IntIconKind.RunDebugTerminalBuildDebugFilled, typeof(RunDebugTerminalBuildDebugFilled), static () => new RunDebugTerminalBuildDebugFilled()),
            new("RunDebugTerminalBuildRunFilled", IconThemeType.Filled, IntIconKind.RunDebugTerminalBuildRunFilled, typeof(RunDebugTerminalBuildRunFilled), static () => new RunDebugTerminalBuildRunFilled()),
            new("RunDebugTerminalBuildTerminalFilled", IconThemeType.Filled, IntIconKind.RunDebugTerminalBuildTerminalFilled, typeof(RunDebugTerminalBuildTerminalFilled), static () => new RunDebugTerminalBuildTerminalFilled()),
            new("RunDebugTerminalBuildBuildOutlined", IconThemeType.Outlined, IntIconKind.RunDebugTerminalBuildBuildOutlined, typeof(RunDebugTerminalBuildBuildOutlined), static () => new RunDebugTerminalBuildBuildOutlined()),
            new("RunDebugTerminalBuildDebugOutlined", IconThemeType.Outlined, IntIconKind.RunDebugTerminalBuildDebugOutlined, typeof(RunDebugTerminalBuildDebugOutlined), static () => new RunDebugTerminalBuildDebugOutlined()),
            new("RunDebugTerminalBuildRunOutlined", IconThemeType.Outlined, IntIconKind.RunDebugTerminalBuildRunOutlined, typeof(RunDebugTerminalBuildRunOutlined), static () => new RunDebugTerminalBuildRunOutlined()),
            new("RunDebugTerminalBuildTerminalOutlined", IconThemeType.Outlined, IntIconKind.RunDebugTerminalBuildTerminalOutlined, typeof(RunDebugTerminalBuildTerminalOutlined), static () => new RunDebugTerminalBuildTerminalOutlined()),
            new("SystemAndMiscInfoFilled", IconThemeType.Filled, IntIconKind.SystemAndMiscInfoFilled, typeof(SystemAndMiscInfoFilled), static () => new SystemAndMiscInfoFilled()),
            new("SystemAndMiscWindowFilled", IconThemeType.Filled, IntIconKind.SystemAndMiscWindowFilled, typeof(SystemAndMiscWindowFilled), static () => new SystemAndMiscWindowFilled()),
            new("SystemAndMiscInfoOutlined", IconThemeType.Outlined, IntIconKind.SystemAndMiscInfoOutlined, typeof(SystemAndMiscInfoOutlined), static () => new SystemAndMiscInfoOutlined()),
            new("SystemAndMiscWindowOutlined", IconThemeType.Outlined, IntIconKind.SystemAndMiscWindowOutlined, typeof(SystemAndMiscWindowOutlined), static () => new SystemAndMiscWindowOutlined()),
            new("VcsBranchFilled", IconThemeType.Filled, IntIconKind.VcsBranchFilled, typeof(VcsBranchFilled), static () => new VcsBranchFilled()),
            new("VcsCommitFilled", IconThemeType.Filled, IntIconKind.VcsCommitFilled, typeof(VcsCommitFilled), static () => new VcsCommitFilled()),
            new("VcsDiffFilled", IconThemeType.Filled, IntIconKind.VcsDiffFilled, typeof(VcsDiffFilled), static () => new VcsDiffFilled()),
            new("VcsBranchOutlined", IconThemeType.Outlined, IntIconKind.VcsBranchOutlined, typeof(VcsBranchOutlined), static () => new VcsBranchOutlined()),
            new("VcsCommitOutlined", IconThemeType.Outlined, IntIconKind.VcsCommitOutlined, typeof(VcsCommitOutlined), static () => new VcsCommitOutlined()),
            new("VcsDiffOutlined", IconThemeType.Outlined, IntIconKind.VcsDiffOutlined, typeof(VcsDiffOutlined), static () => new VcsDiffOutlined()),
        ];
    }
}
