//using MiraAPI.GameOptions;
//using MiraAPI.GameOptions.Attributes;
//using MiraAPI.Utilities;
//using TownOfUs.Roles.Neutral;

//namespace TownOfUs.Options.Roles.Neutral;

//public sealed class IcenbergOptions : AbstractOptionGroup<IcenbergRole>
//{
//    public override string GroupName => TouLocale.Get("TouRoleIcenberg", "Icenberg");

//    [ModdedNumberOption("TouOptionIcenbergKillCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
//    public float KillCooldown { get; set; } = 25f;

//    [ModdedNumberOption("TouOptionIcenbergFreezeCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
//    public float FreezeCooldown { get; set; } = 25f;

//    [ModdedNumberOption("TouOptionIcenbergFreezeDuration", 5f, 15f, 2.5f, MiraNumberSuffixes.Seconds)]
//    public float FreezeDuration { get; set; } = 10f;

//    //[ModdedToggleOption("TouOptionIcenbergMoveInMimicMenu")]
//    //public bool MoveWithMenu { get; set; } = true;

//    //[ModdedNumberOption("TouOptionIcenbergBlizzardCooldown", 10f, 60f, 2.5f, MiraNumberSuffixes.Seconds)]
//    //public float BlizzardCooldown { get; set; } = 25f;

//    [ModdedNumberOption("TouOptionIcenbergBlizzardDuration", 5f, 15f, 2.5f, MiraNumberSuffixes.Seconds)]
//    public float BlizzardDuration { get; set; } = 10f;

//    [ModdedToggleOption("TouOptionIcenbergCan Vent")]
//    public bool CanVent { get; set; } = true;
//}