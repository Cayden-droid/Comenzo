using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Terraria;
using Terraria.GameContent;
using Terraria.ID;
using Terraria.ModLoader;

namespace SecretsOfMana.Items.Weapons.Magic.ReflectionStaff
{
    public class ReflectionStaffMirror : ModProjectile
    {
        public Vector2 offsetFromPlayer;
        public bool initializedOffset = false;

        public override void SetStaticDefaults()
        {
            Main.projFrames[Projectile.type] = 4;
        }
        public override void SetDefaults()
        {
            Projectile.damage = 0;
            Projectile.width = 16;
            Projectile.height = 32;
            Projectile.friendly = true;
            Projectile.tileCollide = false;
            Projectile.ignoreWater = true;
            Projectile.noEnchantmentVisuals = true;
            Projectile.timeLeft = 3600;
            Projectile.aiStyle = 0;
        }

        public void TriggerReflectAnimation()
        {
            // Mark ai[1] = 1f to start animating/despawning
            Projectile.ai[1] = 1f;
            Projectile.netUpdate = true;
        }

       public override void AI()
       {
            Player owner = Main.player[Projectile.owner];
            if (!owner.active || owner.dead || owner.HeldItem.type != ModContent.ItemType<ReflectionStaff>())
            {
                Projectile.Kill();
                return;
            }

            // Keep the mirror alive indefinitely while holding the staff
            Projectile.timeLeft = 2;

            // On the very first frame, record where this mirror spawned relative to the player
            if (!initializedOffset)
            {
                offsetFromPlayer = Projectile.Center - owner.Center;
                initializedOffset = true;
                Projectile.netUpdate = true;
            }

            // Lock the mirror's position to the player's current position + the offset
            Vector2 targetPosition = owner.Center + offsetFromPlayer;
            Projectile.Center = Vector2.Lerp(Projectile.Center, targetPosition, 0.15f);
            Projectile.velocity = Vector2.Zero;

            // Play the shatter/reflect animation when hit by the projectile
            if (Projectile.ai[1] == 1f)
            {
                if (++Projectile.frameCounter >= 5)
                {
                    Projectile.frameCounter = 0;
                    if (++Projectile.frame >= Main.projFrames[Projectile.type])
                    {
                        Projectile.Kill();
                    }
                }
            }
        }

        public override bool PreDraw(ref Color lightColor)
        {
            SpriteEffects spriteEffects = SpriteEffects.None;
            spriteEffects = SpriteEffects.FlipVertically;
            if (Projectile.spriteDirection == -1)
            {
                spriteEffects = SpriteEffects.FlipHorizontally;
            }

            Texture2D texture = TextureAssets.Projectile[Type].Value;
            int frameHeight = texture.Height / Main.projFrames[Type];
            int startY = frameHeight * Projectile.frame;

            Rectangle sourceRectangle = new Rectangle(0, startY, texture.Width, frameHeight);

            Vector2 origin = sourceRectangle.Size() / 2f;

            float offsetX = 20f;
            origin.X = (float)(Projectile.spriteDirection == 1 ? sourceRectangle.Width - offsetX : offsetX);

            Color drawColor = Projectile.GetAlpha(lightColor);
            Main.EntitySpriteDraw(texture, Projectile.Center - Main.screenPosition + new Vector2(0f, Projectile.gfxOffY), 
                sourceRectangle, drawColor, Projectile.rotation, origin, Projectile.scale, spriteEffects, 0);

            return false;
        }
    }
}