using StardewModdingAPI;
using StardewSkillMod.Effects;
using StardewValley;

namespace StardewSkillMod.Skills;

internal sealed class HealSkill
{
    private const float HealRatio = 0.15f;
    private const float StaminaCostRatio = 0.08f;
    private static readonly TimeSpan Cooldown = TimeSpan.FromSeconds(10);

    private readonly IMonitor monitor;
    private readonly HealEffectService effectService;
    private DateTime cooldownEndsAtUtc = DateTime.MinValue;

    public HealSkill(IMonitor monitor, HealEffectService effectService)
    {
        this.monitor = monitor;
        this.effectService = effectService;
    }

    public void TryUse(Farmer player)
    {
        DateTime now = DateTime.UtcNow;

        if (now < this.cooldownEndsAtUtc)
        {
            int secondsRemaining = Math.Max(
                1,
                (int)Math.Ceiling((this.cooldownEndsAtUtc - now).TotalSeconds)
            );

            Game1.showRedMessage($"힐 스킬 쿨타임: {secondsRemaining}초");
            return;
        }

        if (player.health >= player.maxHealth)
        {
            Game1.showRedMessage("이미 체력이 가득 찼습니다.");
            return;
        }

        float staminaCost = Math.Max(1f, player.MaxStamina * StaminaCostRatio);
        if (player.Stamina < staminaCost)
        {
            Game1.showRedMessage("힐 스킬을 사용할 기력이 부족합니다.");
            return;
        }

        int healAmount = Math.Max(1, (int)Math.Ceiling(player.maxHealth * HealRatio));
        int healthBefore = player.health;
        float staminaBefore = player.Stamina;

        player.health = Math.Min(player.maxHealth, player.health + healAmount);
        player.Stamina -= staminaCost;
        player.checkForExhaustion(staminaBefore);

        int actualHealAmount = player.health - healthBefore;
        this.cooldownEndsAtUtc = now + Cooldown;

        this.effectService.Play(player, actualHealAmount);
        Game1.addHUDMessage(
            new HUDMessage($"힐 스킬: 체력 +{actualHealAmount}", HUDMessage.health_type)
        );

        this.monitor.Log(
            $"힐 스킬 사용: 체력 +{actualHealAmount}, 기력 -{staminaCost:0.#}",
            LogLevel.Debug
        );
    }
}
