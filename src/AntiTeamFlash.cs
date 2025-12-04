using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using SwiftlyS2.Shared;
using SwiftlyS2.Shared.GameEventDefinitions;
using SwiftlyS2.Shared.GameEvents;
using SwiftlyS2.Shared.Misc;
using SwiftlyS2.Shared.Players;
using SwiftlyS2.Shared.Plugins;
using SwiftlyS2.Shared.SchemaDefinitions;

namespace AntiTeamFlash;

[PluginMetadata(
    Id = "AntiTeamFlash",
    Version = "1.0.0",
    Name = "Anti Team Flash",
    Author = "St1nixx",
    Description = "Simple Anti Team Flash plugin - prevents teammates from blinding each other."
)]
public class AntiTeamFlash : BasePlugin
{
    private ServiceProvider? _provider;
    private ConfigModel _config = new();
    private Guid _hookGuid;

    public AntiTeamFlash(ISwiftlyCore core)
        : base(core) { }

    public override void Load(bool hotReload)
    {
        // Initialize configuration
        Core.Configuration.InitializeJsonWithModel<ConfigModel>("config.jsonc", "Main")
            .Configure(builder =>
            {
                builder.AddJsonFile("config.jsonc", false, true);
            });

        ServiceCollection services = new();
        services.AddSwiftly(Core);

        services.AddOptionsWithValidateOnStart<ConfigModel>().BindConfiguration("Main");

        _provider = services.BuildServiceProvider();

        var options = _provider.GetRequiredService<IOptions<ConfigModel>>();
        _config = options.Value;

        // Hook the player_blind event (post hook to modify after flash is applied)
        _hookGuid = Core.GameEvent.HookPost<EventPlayerBlind>(OnPlayerBlind);

        Core.Logger.LogInformation("Anti Team Flash loaded successfully!");
    }

    public override void Unload()
    {
        // Unhook the event
        Core.GameEvent.Unhook(_hookGuid);

        _provider?.Dispose();
    }

    private HookResult OnPlayerBlind(EventPlayerBlind @event)
    {
        // Check if plugin is enabled
        if (!_config.Enabled)
        {
            return HookResult.Continue;
        }

        // Get the player being blinded
        IPlayer? player = @event.UserIdPlayer;
        if (player == null || !player.IsValid)
        {
            return HookResult.Continue;
        }

        // Get the attacker (flash thrower) using accessor
        CCSPlayerController? attackerController = @event.Accessor.GetPlayerController("attacker");
        if (attackerController == null || !attackerController.IsValid)
        {
            return HookResult.Continue;
        }

        // Check if player has the required permission (if configured)
        if (!string.IsNullOrEmpty(_config.AccessPermission))
        {
            if (!Core.Permission.PlayerHasPermission(player.SteamID, _config.AccessPermission))
            {
                return HookResult.Continue;
            }
        }

        // Get team numbers
        int attackerTeam = attackerController.TeamNum;
        int playerTeam = player.Controller.TeamNum;

        // Check if attacker and player are on the same team
        if (attackerTeam == playerTeam)
        {
            // Get player and attacker user IDs for comparison
            int attackerId = @event.Attacker;
            int playerId = @event.UserId;

            // If FlashOwner is false or if the player is not the thrower, remove the flash effect
            if (!_config.FlashOwner || attackerId != playerId)
            {
                // Remove the flash effect by setting flash duration to 0
                var playerPawn = player.PlayerPawn;
                if (playerPawn != null)
                {
                    // Set flash duration and alpha to 0 to remove the flash effect
                    playerPawn.FlashDuration = 0.0f;
                    playerPawn.FlashMaxAlpha = 0.0f;
                    playerPawn.FlashDurationUpdated();
                    playerPawn.FlashMaxAlphaUpdated();
                }
            }
        }

        return HookResult.Continue;
    }
}
