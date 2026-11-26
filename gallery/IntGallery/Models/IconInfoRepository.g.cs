// This code is auto generated. Do not modify.
#nullable enable

using System.Collections.Generic;
using AtomUI.Controls;

namespace IntGallery.Models;

public partial class IconInfoRepository
{
    public IconInfoRepository()
    {
        Categories = [
            "Database",
            "Editor",
            "FilesAndNodes",
            "General",
            "Ides",
            "Learn",
            "Plugins",
            "RunDebugTerminalBuild",
            "SystemAndMisc",
            "Vcs",
        ];
    }

    protected partial List<IconInfo> CreateIconInfos(string? category, IconThemeType iconTheme)
    {
        return category switch
        {
            "Database" => CreateDatabaseIconInfos(iconTheme),
            "Editor" => CreateEditorIconInfos(iconTheme),
            "FilesAndNodes" => CreateFilesAndNodesIconInfos(iconTheme),
            "General" => CreateGeneralIconInfos(iconTheme),
            "Ides" => CreateIdesIconInfos(iconTheme),
            "Learn" => CreateLearnIconInfos(iconTheme),
            "Plugins" => CreatePluginsIconInfos(iconTheme),
            "RunDebugTerminalBuild" => CreateRunDebugTerminalBuildIconInfos(iconTheme),
            "SystemAndMisc" => CreateSystemAndMiscIconInfos(iconTheme),
            "Vcs" => CreateVcsIconInfos(iconTheme),
            _ => []
        };
    }

    private static List<IconInfo> CreateDatabaseIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateDatabaseFilledIconInfos(),
            IconThemeType.Outlined => CreateDatabaseOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateDatabaseFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "DatabaseDataSourceFilled",
                Category = "Database",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.DatabaseDataSourceFilled),
                Creator = () => new AtomUI.Icons.Int.DatabaseDataSourceFilled()
            },
            new IconInfo {
                Name = "DatabaseTableFilled",
                Category = "Database",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.DatabaseTableFilled),
                Creator = () => new AtomUI.Icons.Int.DatabaseTableFilled()
            },
        ];
    }

    private static List<IconInfo> CreateDatabaseOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "DatabaseDataSourceOutlined",
                Category = "Database",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.DatabaseDataSourceOutlined),
                Creator = () => new AtomUI.Icons.Int.DatabaseDataSourceOutlined()
            },
            new IconInfo {
                Name = "DatabaseTableOutlined",
                Category = "Database",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.DatabaseTableOutlined),
                Creator = () => new AtomUI.Icons.Int.DatabaseTableOutlined()
            },
        ];
    }

    private static List<IconInfo> CreateEditorIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateEditorFilledIconInfos(),
            IconThemeType.Outlined => CreateEditorOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateEditorFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "EditorCodeFilled",
                Category = "Editor",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.EditorCodeFilled),
                Creator = () => new AtomUI.Icons.Int.EditorCodeFilled()
            },
            new IconInfo {
                Name = "EditorInspectionFilled",
                Category = "Editor",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.EditorInspectionFilled),
                Creator = () => new AtomUI.Icons.Int.EditorInspectionFilled()
            },
            new IconInfo {
                Name = "EditorSplitVerticalFilled",
                Category = "Editor",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.EditorSplitVerticalFilled),
                Creator = () => new AtomUI.Icons.Int.EditorSplitVerticalFilled()
            },
        ];
    }

    private static List<IconInfo> CreateEditorOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "EditorCodeOutlined",
                Category = "Editor",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.EditorCodeOutlined),
                Creator = () => new AtomUI.Icons.Int.EditorCodeOutlined()
            },
            new IconInfo {
                Name = "EditorInspectionOutlined",
                Category = "Editor",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.EditorInspectionOutlined),
                Creator = () => new AtomUI.Icons.Int.EditorInspectionOutlined()
            },
            new IconInfo {
                Name = "EditorSplitVerticalOutlined",
                Category = "Editor",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.EditorSplitVerticalOutlined),
                Creator = () => new AtomUI.Icons.Int.EditorSplitVerticalOutlined()
            },
        ];
    }

    private static List<IconInfo> CreateFilesAndNodesIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateFilesAndNodesFilledIconInfos(),
            IconThemeType.Outlined => CreateFilesAndNodesOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateFilesAndNodesFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "FilesAndNodesFileTextFilled",
                Category = "FilesAndNodes",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.FilesAndNodesFileTextFilled),
                Creator = () => new AtomUI.Icons.Int.FilesAndNodesFileTextFilled()
            },
            new IconInfo {
                Name = "FilesAndNodesFolderFilled",
                Category = "FilesAndNodes",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.FilesAndNodesFolderFilled),
                Creator = () => new AtomUI.Icons.Int.FilesAndNodesFolderFilled()
            },
            new IconInfo {
                Name = "FilesAndNodesModuleFilled",
                Category = "FilesAndNodes",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.FilesAndNodesModuleFilled),
                Creator = () => new AtomUI.Icons.Int.FilesAndNodesModuleFilled()
            },
        ];
    }

    private static List<IconInfo> CreateFilesAndNodesOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "FilesAndNodesFileTextOutlined",
                Category = "FilesAndNodes",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.FilesAndNodesFileTextOutlined),
                Creator = () => new AtomUI.Icons.Int.FilesAndNodesFileTextOutlined()
            },
            new IconInfo {
                Name = "FilesAndNodesFolderOutlined",
                Category = "FilesAndNodes",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.FilesAndNodesFolderOutlined),
                Creator = () => new AtomUI.Icons.Int.FilesAndNodesFolderOutlined()
            },
            new IconInfo {
                Name = "FilesAndNodesModuleOutlined",
                Category = "FilesAndNodes",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.FilesAndNodesModuleOutlined),
                Creator = () => new AtomUI.Icons.Int.FilesAndNodesModuleOutlined()
            },
        ];
    }

    private static List<IconInfo> CreateGeneralIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateGeneralFilledIconInfos(),
            IconThemeType.Outlined => CreateGeneralOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateGeneralFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "GeneralAddFilled",
                Category = "General",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.GeneralAddFilled),
                Creator = () => new AtomUI.Icons.Int.GeneralAddFilled()
            },
            new IconInfo {
                Name = "GeneralCloseFilled",
                Category = "General",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.GeneralCloseFilled),
                Creator = () => new AtomUI.Icons.Int.GeneralCloseFilled()
            },
            new IconInfo {
                Name = "GeneralFilterFilled",
                Category = "General",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.GeneralFilterFilled),
                Creator = () => new AtomUI.Icons.Int.GeneralFilterFilled()
            },
            new IconInfo {
                Name = "GeneralRefreshFilled",
                Category = "General",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.GeneralRefreshFilled),
                Creator = () => new AtomUI.Icons.Int.GeneralRefreshFilled()
            },
            new IconInfo {
                Name = "GeneralSearchFilled",
                Category = "General",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.GeneralSearchFilled),
                Creator = () => new AtomUI.Icons.Int.GeneralSearchFilled()
            },
            new IconInfo {
                Name = "GeneralSettingsFilled",
                Category = "General",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.GeneralSettingsFilled),
                Creator = () => new AtomUI.Icons.Int.GeneralSettingsFilled()
            },
        ];
    }

    private static List<IconInfo> CreateGeneralOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "GeneralAddOutlined",
                Category = "General",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.GeneralAddOutlined),
                Creator = () => new AtomUI.Icons.Int.GeneralAddOutlined()
            },
            new IconInfo {
                Name = "GeneralCloseOutlined",
                Category = "General",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.GeneralCloseOutlined),
                Creator = () => new AtomUI.Icons.Int.GeneralCloseOutlined()
            },
            new IconInfo {
                Name = "GeneralFilterOutlined",
                Category = "General",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.GeneralFilterOutlined),
                Creator = () => new AtomUI.Icons.Int.GeneralFilterOutlined()
            },
            new IconInfo {
                Name = "GeneralRefreshOutlined",
                Category = "General",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.GeneralRefreshOutlined),
                Creator = () => new AtomUI.Icons.Int.GeneralRefreshOutlined()
            },
            new IconInfo {
                Name = "GeneralSearchOutlined",
                Category = "General",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.GeneralSearchOutlined),
                Creator = () => new AtomUI.Icons.Int.GeneralSearchOutlined()
            },
            new IconInfo {
                Name = "GeneralSettingsOutlined",
                Category = "General",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.GeneralSettingsOutlined),
                Creator = () => new AtomUI.Icons.Int.GeneralSettingsOutlined()
            },
        ];
    }

    private static List<IconInfo> CreateIdesIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateIdesFilledIconInfos(),
            IconThemeType.Outlined => CreateIdesOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateIdesFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "IdesDevToolsFilled",
                Category = "Ides",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.IdesDevToolsFilled),
                Creator = () => new AtomUI.Icons.Int.IdesDevToolsFilled()
            },
            new IconInfo {
                Name = "IdesSelectorCssFilled",
                Category = "Ides",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.IdesSelectorCssFilled),
                Creator = () => new AtomUI.Icons.Int.IdesSelectorCssFilled()
            },
        ];
    }

    private static List<IconInfo> CreateIdesOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "IdesDevToolsOutlined",
                Category = "Ides",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.IdesDevToolsOutlined),
                Creator = () => new AtomUI.Icons.Int.IdesDevToolsOutlined()
            },
            new IconInfo {
                Name = "IdesSelectorCssOutlined",
                Category = "Ides",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.IdesSelectorCssOutlined),
                Creator = () => new AtomUI.Icons.Int.IdesSelectorCssOutlined()
            },
        ];
    }

    private static List<IconInfo> CreateLearnIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateLearnFilledIconInfos(),
            IconThemeType.Outlined => CreateLearnOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateLearnFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "LearnCheckpointFilled",
                Category = "Learn",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.LearnCheckpointFilled),
                Creator = () => new AtomUI.Icons.Int.LearnCheckpointFilled()
            },
            new IconInfo {
                Name = "LearnLessonFilled",
                Category = "Learn",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.LearnLessonFilled),
                Creator = () => new AtomUI.Icons.Int.LearnLessonFilled()
            },
        ];
    }

    private static List<IconInfo> CreateLearnOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "LearnCheckpointOutlined",
                Category = "Learn",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.LearnCheckpointOutlined),
                Creator = () => new AtomUI.Icons.Int.LearnCheckpointOutlined()
            },
            new IconInfo {
                Name = "LearnLessonOutlined",
                Category = "Learn",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.LearnLessonOutlined),
                Creator = () => new AtomUI.Icons.Int.LearnLessonOutlined()
            },
        ];
    }

    private static List<IconInfo> CreatePluginsIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreatePluginsFilledIconInfos(),
            IconThemeType.Outlined => CreatePluginsOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreatePluginsFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "PluginsEndpointFilled",
                Category = "Plugins",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.PluginsEndpointFilled),
                Creator = () => new AtomUI.Icons.Int.PluginsEndpointFilled()
            },
            new IconInfo {
                Name = "PluginsPluginFilled",
                Category = "Plugins",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.PluginsPluginFilled),
                Creator = () => new AtomUI.Icons.Int.PluginsPluginFilled()
            },
        ];
    }

    private static List<IconInfo> CreatePluginsOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "PluginsEndpointOutlined",
                Category = "Plugins",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.PluginsEndpointOutlined),
                Creator = () => new AtomUI.Icons.Int.PluginsEndpointOutlined()
            },
            new IconInfo {
                Name = "PluginsPluginOutlined",
                Category = "Plugins",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.PluginsPluginOutlined),
                Creator = () => new AtomUI.Icons.Int.PluginsPluginOutlined()
            },
        ];
    }

    private static List<IconInfo> CreateRunDebugTerminalBuildIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateRunDebugTerminalBuildFilledIconInfos(),
            IconThemeType.Outlined => CreateRunDebugTerminalBuildOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateRunDebugTerminalBuildFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "RunDebugTerminalBuildBuildFilled",
                Category = "RunDebugTerminalBuild",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.RunDebugTerminalBuildBuildFilled),
                Creator = () => new AtomUI.Icons.Int.RunDebugTerminalBuildBuildFilled()
            },
            new IconInfo {
                Name = "RunDebugTerminalBuildDebugFilled",
                Category = "RunDebugTerminalBuild",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.RunDebugTerminalBuildDebugFilled),
                Creator = () => new AtomUI.Icons.Int.RunDebugTerminalBuildDebugFilled()
            },
            new IconInfo {
                Name = "RunDebugTerminalBuildRunFilled",
                Category = "RunDebugTerminalBuild",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.RunDebugTerminalBuildRunFilled),
                Creator = () => new AtomUI.Icons.Int.RunDebugTerminalBuildRunFilled()
            },
            new IconInfo {
                Name = "RunDebugTerminalBuildTerminalFilled",
                Category = "RunDebugTerminalBuild",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.RunDebugTerminalBuildTerminalFilled),
                Creator = () => new AtomUI.Icons.Int.RunDebugTerminalBuildTerminalFilled()
            },
        ];
    }

    private static List<IconInfo> CreateRunDebugTerminalBuildOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "RunDebugTerminalBuildBuildOutlined",
                Category = "RunDebugTerminalBuild",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.RunDebugTerminalBuildBuildOutlined),
                Creator = () => new AtomUI.Icons.Int.RunDebugTerminalBuildBuildOutlined()
            },
            new IconInfo {
                Name = "RunDebugTerminalBuildDebugOutlined",
                Category = "RunDebugTerminalBuild",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.RunDebugTerminalBuildDebugOutlined),
                Creator = () => new AtomUI.Icons.Int.RunDebugTerminalBuildDebugOutlined()
            },
            new IconInfo {
                Name = "RunDebugTerminalBuildRunOutlined",
                Category = "RunDebugTerminalBuild",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.RunDebugTerminalBuildRunOutlined),
                Creator = () => new AtomUI.Icons.Int.RunDebugTerminalBuildRunOutlined()
            },
            new IconInfo {
                Name = "RunDebugTerminalBuildTerminalOutlined",
                Category = "RunDebugTerminalBuild",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.RunDebugTerminalBuildTerminalOutlined),
                Creator = () => new AtomUI.Icons.Int.RunDebugTerminalBuildTerminalOutlined()
            },
        ];
    }

    private static List<IconInfo> CreateSystemAndMiscIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateSystemAndMiscFilledIconInfos(),
            IconThemeType.Outlined => CreateSystemAndMiscOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateSystemAndMiscFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "SystemAndMiscInfoFilled",
                Category = "SystemAndMisc",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.SystemAndMiscInfoFilled),
                Creator = () => new AtomUI.Icons.Int.SystemAndMiscInfoFilled()
            },
            new IconInfo {
                Name = "SystemAndMiscWindowFilled",
                Category = "SystemAndMisc",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.SystemAndMiscWindowFilled),
                Creator = () => new AtomUI.Icons.Int.SystemAndMiscWindowFilled()
            },
        ];
    }

    private static List<IconInfo> CreateSystemAndMiscOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "SystemAndMiscInfoOutlined",
                Category = "SystemAndMisc",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.SystemAndMiscInfoOutlined),
                Creator = () => new AtomUI.Icons.Int.SystemAndMiscInfoOutlined()
            },
            new IconInfo {
                Name = "SystemAndMiscWindowOutlined",
                Category = "SystemAndMisc",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.SystemAndMiscWindowOutlined),
                Creator = () => new AtomUI.Icons.Int.SystemAndMiscWindowOutlined()
            },
        ];
    }

    private static List<IconInfo> CreateVcsIconInfos(IconThemeType iconTheme)
    {
        return iconTheme switch
        {
            IconThemeType.Filled => CreateVcsFilledIconInfos(),
            IconThemeType.Outlined => CreateVcsOutlinedIconInfos(),
            _ => []
        };
    }

    private static List<IconInfo> CreateVcsFilledIconInfos()
    {
        return [
            new IconInfo {
                Name = "VcsBranchFilled",
                Category = "Vcs",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.VcsBranchFilled),
                Creator = () => new AtomUI.Icons.Int.VcsBranchFilled()
            },
            new IconInfo {
                Name = "VcsCommitFilled",
                Category = "Vcs",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.VcsCommitFilled),
                Creator = () => new AtomUI.Icons.Int.VcsCommitFilled()
            },
            new IconInfo {
                Name = "VcsDiffFilled",
                Category = "Vcs",
                ThemeType = IconThemeType.Filled,
                IconType = typeof(AtomUI.Icons.Int.VcsDiffFilled),
                Creator = () => new AtomUI.Icons.Int.VcsDiffFilled()
            },
        ];
    }

    private static List<IconInfo> CreateVcsOutlinedIconInfos()
    {
        return [
            new IconInfo {
                Name = "VcsBranchOutlined",
                Category = "Vcs",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.VcsBranchOutlined),
                Creator = () => new AtomUI.Icons.Int.VcsBranchOutlined()
            },
            new IconInfo {
                Name = "VcsCommitOutlined",
                Category = "Vcs",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.VcsCommitOutlined),
                Creator = () => new AtomUI.Icons.Int.VcsCommitOutlined()
            },
            new IconInfo {
                Name = "VcsDiffOutlined",
                Category = "Vcs",
                ThemeType = IconThemeType.Outlined,
                IconType = typeof(AtomUI.Icons.Int.VcsDiffOutlined),
                Creator = () => new AtomUI.Icons.Int.VcsDiffOutlined()
            },
        ];
    }
}
