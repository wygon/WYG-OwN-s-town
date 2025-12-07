using MiraAPI.GameOptions;
using MiraAPI.GameOptions.Attributes;
using MiraAPI.GameOptions.OptionTypes;
using MiraAPI.Utilities;
using TownOfUs.Roles.Impostor;

namespace TownOfUs.Options.Roles.Impostor;

public sealed class NoclipOptions : AbstractOptionGroup<NoclipRole>
{
    public override string GroupName => TouLocale.Get("TouRoleNoclip", "Noclip");

    [ModdedNumberOption("Noclip Cooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
    public float NoclipCooldown { get; set; } = 25f;

    [ModdedNumberOption("Noclip Duration", 5f, 15f, 1f, MiraNumberSuffixes.Seconds)]
    public float NoclipDuration { get; set; } = 10f;
    [ModdedNumberOption("Wall Walks Uses Per Round", 0f, 10f, 1f, MiraNumberSuffixes.None, "0", true)]
    public float MaxNoclips { get; set; } = 0f;

    [ModdedToggleOption("Noclipling Can Vent")]
    public bool CanVent { get; set; } = true;
}