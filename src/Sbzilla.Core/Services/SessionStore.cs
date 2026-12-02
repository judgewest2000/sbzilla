using System.Text.Json;
using Sbzilla.ServiceBus;

namespace Sbzilla.Services;

/// <summary>An open entity window, as remembered between runs.</summary>
public sealed class SessionTab
{
    public string NamespaceId { get; set; } = "";
    public EntityKind Kind { get; set; }
    public string Name { get; set; } = "";
    public string? Topic { get; set; }
    public MessageSource Source { get; set; }
}

/// <summary>Where the entity tabs are shown: a strip along the top, a vertical list (for lots of tabs) on either side, or a list under the namespace explorer.</summary>
public enum TabPosition { Top, Left, Right, BelowNamespaces }

public sealed class SessionState
{
    public List<SessionTab> Tabs { get; set; } = new();
    public int SelectedIndex { get; set; }
    public TabPosition TabPosition { get; set; }
    /// <summary>Width of the vertical tab list when <see cref="TabPosition"/> is Left or Right.</summary>
    public double TabListWidth { get; set; } = DefaultTabListWidth;
    /// <summary>Height of the tab list when <see cref="TabPosition"/> is BelowNamespaces.</summary>
    public double TabListHeight { get; set; } = DefaultTabListHeight;

    public const double DefaultTabListWidth = 260;
    public const double DefaultTabListHeight = 360;
}

/// <summary>Persists open entity windows to %LOCALAPPDATA%\Sbzilla\session.json.</summary>
public sealed class SessionStore
{
    public SessionStore(string? rootDirectory = null)
    {
        RootDirectory = rootDirectory ?? ConnectionStore.DefaultRoot;
    }

    public string RootDirectory { get; }
    private string FilePath => Path.Combine(RootDirectory, "session.json");

    public SessionState Load()
    {
        try
        {
            return File.Exists(FilePath)
                ? JsonSerializer.Deserialize<SessionState>(File.ReadAllText(FilePath), ConnectionStore.JsonOptions) ?? new()
                : new();
        }
        catch (Exception ex) when (ex is JsonException or IOException)
        {
            return new();
        }
    }

    public void Save(SessionState state)
    {
        Directory.CreateDirectory(RootDirectory);
        var temp = FilePath + ".tmp";
        File.WriteAllText(temp, JsonSerializer.Serialize(state, ConnectionStore.JsonOptions));
        File.Move(temp, FilePath, overwrite: true);
    }
}
