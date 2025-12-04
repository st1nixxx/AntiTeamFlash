namespace AntiTeamFlash;

public class ConfigModel
{
    /// <summary>
    /// Enable or disable the plugin.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Whether to blind the thrower of the flash.
    /// </summary>
    public bool FlashOwner { get; set; } = true;

    /// <summary>
    /// Access permission required to get anti-flash protection.
    /// Leave blank for public access.
    /// </summary>
    public string AccessPermission { get; set; } = "";
}
