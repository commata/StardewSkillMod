using StardewModdingAPI;
using StardewModdingAPI.Events;
using StardewSkillMod.Effects;
using StardewSkillMod.Skills;
using StardewValley;

namespace StardewSkillMod;

public sealed class ModEntry : Mod
{
    private HealSkill? healSkill;

    public override void Entry(IModHelper helper)
    {
        this.healSkill = new HealSkill(this.Monitor, new HealEffectService());
        helper.Events.Input.ButtonPressed += this.OnButtonPressed;
    }

    private void OnButtonPressed(object? sender, ButtonPressedEventArgs e)
    {
        if (e.Button != SButton.E || !Context.IsWorldReady || !Context.IsPlayerFree)
            return;

        // E is also a default menu key, so prevent the base game action when using the skill.
        this.Helper.Input.Suppress(e.Button);
        this.healSkill?.TryUse(Game1.player);
    }
}
