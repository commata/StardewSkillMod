using Microsoft.Xna.Framework;
using StardewValley;

namespace StardewSkillMod.Effects;

internal sealed class HealEffectService
{
    private const int ParticleCount = 12;
    private static readonly Rectangle ParticleSource = new(114, 46, 2, 2);

    public void Play(Farmer player, int healedAmount)
    {
        GameLocation? location = player.currentLocation;
        if (location is null)
            return;

        player.Halt();
        player.FarmerSprite.animateOnce(FarmerSprite.cheer, 420f, 1);

        this.SpawnCoreEffects(location, player);
        this.SpawnRisingParticles(location, player);

        location.debris.Add(
            new Debris(
                healedAmount,
                player.getStandingPosition(),
                Color.LimeGreen,
                1f,
                player
            )
        );

        Game1.playSound("healSound");
    }

    private void SpawnCoreEffects(GameLocation location, Farmer player)
    {
        location.temporarySprites.Add(
            new TemporaryAnimatedSprite(
                10,
                new Vector2(-32f, -80f),
                Color.LightGreen,
                animationLength: 8,
                flipped: false,
                animationInterval: 65f
            )
            {
                attachedCharacter = player,
                positionFollowsAttachedCharacter = true,
                scale = 0.85f,
                scaleChange = 0.025f,
                alphaFade = 0.012f,
                drawAboveAlwaysFront = true
            }
        );

        location.temporarySprites.Add(
            new TemporaryAnimatedSprite(
                11,
                new Vector2(-32f, -104f),
                Color.Gold,
                animationLength: 8,
                flipped: false,
                animationInterval: 70f
            )
            {
                attachedCharacter = player,
                positionFollowsAttachedCharacter = true,
                delayBeforeAnimationStart = 90,
                scale = 0.7f,
                scaleChange = 0.018f,
                alphaFade = 0.014f,
                drawAboveAlwaysFront = true
            }
        );
    }

    private void SpawnRisingParticles(GameLocation location, Farmer player)
    {
        for (int i = 0; i < ParticleCount; i++)
        {
            float angle = MathHelper.TwoPi * i / ParticleCount;
            float radius = 28f + (i % 3) * 6f;
            Vector2 offset = new(
                32f + MathF.Cos(angle) * radius,
                -58f + MathF.Sin(angle) * 18f
            );
            Color color = i % 2 == 0 ? Color.LimeGreen : Color.Gold;

            location.temporarySprites.Add(
                new TemporaryAnimatedSprite(
                    "LooseSprites\\Cursors2",
                    ParticleSource,
                    80f,
                    5,
                    1,
                    offset,
                    flicker: false,
                    flipped: false,
                    layerDepth: 1f,
                    alphaFade: 0f,
                    color: color,
                    scale: 4f,
                    scaleChange: -0.01f,
                    rotation: 0f,
                    rotationChange: 0f
                )
                {
                    attachedCharacter = player,
                    positionFollowsAttachedCharacter = true,
                    motion = new Vector2(
                        MathF.Cos(angle) * 0.35f,
                        -1.4f - (i % 3) * 0.15f
                    ),
                    acceleration = new Vector2(0f, -0.01f),
                    delayBeforeAnimationStart = i * 35,
                    alphaFade = 0.015f,
                    drawAboveAlwaysFront = true
                }
            );
        }
    }
}
