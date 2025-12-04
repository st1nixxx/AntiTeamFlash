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

        _hookGuid = Core.GameEvent.HookPost<EventPlayerBlind>(OnPlayerBlind);
    }

    public override void Unload()
    {
        Core.GameEvent.Unhook(_hookGuid);
        _provider?.Dispose();
    }

    private HookResult OnPlayerBlind(EventPlayerBlind @event)
    {
        if (!_config.Enabled)
            return HookResult.Continue;

        IPlayer? player = @event.UserIdPlayer;
        if (player == null || !player.IsValid)
            return HookResult.Continue;

        CCSPlayerController? attackerController = @event.Accessor.GetPlayerController("attacker");
        if (attackerController == null || !attackerController.IsValid)
            return HookResult.Continue;

        if (!string.IsNullOrEmpty(_config.AccessPermission))
        {
            if (!Core.Permission.PlayerHasPermission(player.SteamID, _config.AccessPermission))
                return HookResult.Continue;
        }

        int attackerTeam = attackerController.TeamNum;
        int playerTeam = player.Controller.TeamNum;

        if (attackerTeam == playerTeam)
        {
            int attackerId = @event.Attacker;
            int playerId = @event.UserId;

            if (!_config.FlashOwner || attackerId != playerId)
            {
                var playerPawn = player.PlayerPawn;
                if (playerPawn != null)
                {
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
