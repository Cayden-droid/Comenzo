using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;
using static Terraria.ModLoader.ModContent;

namespace SecretsOfMana.Items.Weapons.Magic.ReflectionStaff
{
    public class ReflectionStaffProjectile : ModProjectile
    {
        // Placeholder sprite until ReflectionStaffProjectile.png exists
        public override string Texture => "Terraria/Images/Projectile_" + ProjectileID.AmethystBolt;
        private const float BounceSpeed = 12.5f;
        private int TargetMirrorSlot
        {
            get => (int)Projectile.ai[0];
            set => Projectile.ai[0] = value;
        }

        public override void SetDefaults()
        {
            Projectile.width = 8;
            Projectile.height = 8;
            Projectile.friendly = true;
            Projectile.DamageType = DamageClass.Magic;
            Projectile.timeLeft = 600;
            Projectile.tileCollide = false;
            Projectile.penetrate = -1;
        }

        public override void AI()
        {
            // Rotate sprite to face travel direction (optional, adjust if sprite faces up)
            if (Projectile.velocity.LengthSquared() > 0.01f)
            {
                Projectile.rotation = Projectile.velocity.ToRotation() + MathHelper.PiOver2;
            }

            // If TargetMirrorSlot is -1, we finished bouncing through all mirrors—just fly straight
            if (TargetMirrorSlot < 0 || TargetMirrorSlot >= ReflectionStaff.MirrorCount)
                return;

            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead)
            {
                Projectile.Kill();
                return;
            }

            Projectile.position += owner.position - owner.oldPosition;

            int mirrorType = ModContent.ProjectileType<ReflectionStaffMirror>();
            Projectile currentMirror = FindMirrorBySlot(TargetMirrorSlot, mirrorType, Projectile.owner);

            if (currentMirror == null)
            {
                TargetMirrorSlot++;
                return;
            }

            // Calculate where the mirror is right now using its exact offset from the player
            // (Avoids 1-frame jitter if the mirror's index in Main.projectile hasn't run AI() yet this tick)
            Vector2 mirrorTargetPos = currentMirror.Center;
            if (currentMirror.ModProjectile is ReflectionStaffMirror mirrorMod && mirrorMod. initializedOffset)
            {
                mirrorTargetPos = owner.Center + mirrorMod.offsetFromPlayer;
            }

            Vector2 toMirror = mirrorTargetPos - Projectile.Center;
            float distanceToMirror = toMirror.Length();

            // 2. If the projectile will reach the mirror on this frame, snap and bounce immediately
            if (distanceToMirror <= BounceSpeed || Projectile.Hitbox.Intersects(currentMirror.Hitbox))
            {
                Projectile.Center = mirrorTargetPos;
                // SoundEngine.PlaySound(SoundID.Item150, Projectile.Center);

                if (currentMirror.ModProjectile is ReflectionStaffMirror mirrorModProj)
                {
                    mirrorModProj.TriggerReflectAnimation();
                }

                int nextSlot = TargetMirrorSlot + 1;
                Projectile nextMirror = FindMirrorBySlot(nextSlot, mirrorType, Projectile.owner);

                if (nextMirror != null)
                {
                    Vector2 nextMirrorPos = nextMirror.Center;
                    if (nextMirror.ModProjectile is ReflectionStaffMirror nextMirrorMod && nextMirrorMod.initializedOffset)
                    {
                        nextMirrorPos = owner.Center + nextMirrorMod.offsetFromPlayer;
                    }

                    Projectile.velocity = (nextMirrorPos - Projectile.Center).SafeNormalize(Vector2.UnitX) * BounceSpeed;
                    TargetMirrorSlot = nextSlot;
                }
                else
                {
                    // Final mirror reached: launch toward the cursor in normal world space
                    if (Main.myPlayer == Projectile.owner)
                    {
                        Projectile.velocity = (Main.MouseWorld - Projectile.Center).SafeNormalize(Vector2.UnitX) * BounceSpeed;
                    }
                    TargetMirrorSlot = -1;
                }

                Projectile.netUpdate = true;
            }
            else
            {
                // Steer smoothly toward the mirror at a constant relative speed
                Projectile.velocity = (toMirror / distanceToMirror) * BounceSpeed;
            }
        }

        private static Projectile FindMirrorBySlot(int slot, int mirrorType, int owner)
        {
            if (slot < 0 || slot >= ReflectionStaff.MirrorCount)
                return null;

            for (int i = 0; i < Main.maxProjectiles; i++)
            {
                Projectile p = Main.projectile[i];
                // Must be active, owned by player, a mirror, matching slot, and not already shattering (ai[1] == 0)
                if (p.active && p.owner == owner && p.type == mirrorType && (int)p.ai[0] == slot && p.ai[1] == 0f)
                {
                    return p;
                }
            }
            return null;
        }
    }
}
