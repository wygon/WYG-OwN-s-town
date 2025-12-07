using MiraAPI.Events;
using MiraAPI.GameOptions;
using MiraAPI.Modifiers;
using System.Runtime.CompilerServices;
using TownOfUs.Events.TouEvents;
using TownOfUs.Options.Roles.Impostor;

namespace TownOfUs.Modifiers.Impostor;

public sealed class NoclipNoclipModifier : ConcealedModifier
{
    public override string ModifierName => "Noclip";
    public override float Duration => OptionGroupSingleton<NoclipOptions>.Instance.NoclipDuration;
    public override bool HideOnUi => true;
    public override bool AutoStart => true;
    public override void OnActivate()
    {
        if (Player.AmOwner)
        {
            TouAudio.PlaySound(TouAudio.SwooperActivateSound);
            Player.Collider.enabled = false;
        }

        //var touAbilityEvent = new TouAbilityEvent(AbilityType.NoclipNoclip, Player);
        //MiraEventManager.InvokeEvent(touAbilityEvent);
    }

    public override void OnDeath(DeathReason reason)
    {
        Close();
    }

    public override void OnMeetingStart()
    {
        Close();
    }

    public override void OnDeactivate()
    {
        base.OnDeactivate();
        Close();
        //MiraEventManager.InvokeEvent(new TouAbilityEvent(AbilityType.NoclipUnNoclip, Player));
    }

    private void Close()
    {
        Player.Collider.enabled = true;
        Player.RemoveModifier(this);
    }

}