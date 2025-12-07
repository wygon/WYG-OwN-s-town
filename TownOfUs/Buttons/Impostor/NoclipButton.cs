using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using MiraAPI.Utilities.Assets;
using TownOfUs.Modifiers;
using TownOfUs.Modifiers.Impostor;
using TownOfUs.Modifiers.Neutral;
using TownOfUs.Options.Roles.Impostor;
using TownOfUs.Roles.Impostor;
using UnityEngine;

namespace TownOfUs.Buttons.Impostor;

public sealed class NoclipButton : TownOfUsRoleButton<NoclipRole>
{
    public override Color TextOutlineColor => TownOfUsColors.Impostor;
    public override string Name => TouLocale.GetParsed("TouRoleNoclip", "Noclip");
    public override BaseKeybind Keybind => Keybinds.SecondaryAction;
    public override float Cooldown => Math.Clamp(OptionGroupSingleton<NoclipOptions>.Instance.NoclipCooldown + MapCooldown, 5f, 120f);
    public override float EffectDuration => OptionGroupSingleton<NoclipOptions>.Instance.NoclipDuration;
    public override int MaxUses => (int)OptionGroupSingleton<NoclipOptions>.Instance.MaxNoclips;
    public override LoadableAsset<Sprite> Sprite => TouImpAssets.SwoopSprite;

    public override void ClickHandler()
    {
        if (!CanUse())
        {
            return;
        }

        OnClick();
        Button?.SetDisabled();
        if (EffectActive)
        {
            Timer = Cooldown;
            EffectActive = false;
        }
        else if (HasEffect)
        {
            EffectActive = true;
            Timer = EffectDuration;
        }
        else
        {
            Timer = Cooldown;
        }
    }

    public override bool CanUse()
    {
        if (HudManager.Instance.Chat.IsOpenOrOpening || MeetingHud.Instance)
        {
            return false;
        }

        if (PlayerControl.LocalPlayer.HasModifier<GlitchHackedModifier>() || PlayerControl.LocalPlayer
                .GetModifiers<DisabledModifier>().Any(x => !x.CanUseAbilities))
        {
            return false;
        }

        return ((Timer <= 0 && !EffectActive) || (EffectActive && Timer <= EffectDuration - 2f));
    }

    protected override void OnClick()
    {
        if (!EffectActive)
        {
            PlayerControl.LocalPlayer.RpcAddModifier<NoclipNoclipModifier>();
            UsesLeft--;
            if (MaxUses != 0)
            {
                Button?.SetUsesRemaining(UsesLeft);
            }
        }
        else
        {
            PlayerControl.LocalPlayer.RpcRemoveModifier<NoclipNoclipModifier>();
        }
    }

    public override void OnEffectEnd()
    {
        if (!PlayerControl.LocalPlayer.HasModifier<NoclipNoclipModifier>())
        {
            return;
        }

        PlayerControl.LocalPlayer.RpcRemoveModifier<NoclipNoclipModifier>();
    }
}