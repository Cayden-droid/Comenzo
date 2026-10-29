using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.ID;
using Terraria.ModLoader;

namespace SecretsOfMana.Items.Weapons.Magic.ReflectionStaff
{
    public class ReflectionStaff : ModItem
    {
        public const int MirrorCount = 6;
        public readonly int[] mirrorIndices = new int[MirrorCount] { -1, -1, -1, -1, -1, -1 };

        private const int MirrorRespawnDelay = 300; // 2 seconds
        private int respawnTimer = 0;

        public override void SetDefaults()
        {
            Item.useStyle = ItemUseStyleID.Shoot;
            Item.useAnimation = 40;
            Item.useTime = 40;
            Item.damage = 500;
            Item.knockBack = 5f;
            Item.width = 24;
            Item.height = 48;
            Item.scale = 1f;
            Item.UseSound = SoundID.Item1;
            Item.value = Item.buyPrice(gold: 75);
            Item.DamageType = DamageClass.Magic;
            Item.shoot = ModContent.ProjectileType<ReflectionStaffProjectile>();
            Item.shootSpeed = 10f;
            Item.noMelee = true;
        }

        public override void HoldItem(Player player)
        {
            if (player.whoAmI != Main.myPlayer) return;

            int mirrorType = ModContent.ProjectileType<ReflectionStaffMirror>();

            // 1. Check if ANY of the 6 mirrors are still alive (or finishing their break animation)
            bool anyMirrorAlive = false;
            for (int i = 0; i < mirrorIndices.Length; i++)
            {
                if (MirrorExists(mirrorIndices[i], mirrorType, player))
                {
                    anyMirrorAlive = true;
                    break;
                }
            }

            // If at least one mirror is still out, keep the cooldown timer reset and do nothing
            if (anyMirrorAlive)
            {
                respawnTimer = MirrorRespawnDelay;
                return;
            }

            // 2. All 6 mirrors are broken! Count down the cooldown timer
            if (respawnTimer > 0)
            {
                respawnTimer--;
                return;
            }

            // 3. Cooldown finished: spawn a fresh set of 6 mirrors all at once
            for (int i = 0; i < mirrorIndices.Length; i++)
            {
                float randomX = Main.rand.NextFloat(-400f, 400f);
                float randomY = Main.rand.NextFloat(-400f, 400f);
                Vector2 spawnPosition = player.Center + new Vector2(randomX, randomY);

                mirrorIndices[i] = Projectile.NewProjectile(player.GetSource_ItemUse(Item), spawnPosition, Vector2.Zero, mirrorType, 0, 0f, player.whoAmI, ai0: i);
            }

            // Reset timer for the next cycle
            respawnTimer = MirrorRespawnDelay;
        }

        private static bool MirrorExists(int index, int mirrorType, Player player)
        {
            return index >= 0
                && index < Main.maxProjectiles
                && Main.projectile[index].active
                && Main.projectile[index].type == mirrorType
                && Main.projectile[index].owner == player.whoAmI;
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            int mirrorType = ModContent.ProjectileType<ReflectionStaffMirror>();
            float speed = velocity.Length();

            for (int i = 0; i < mirrorIndices.Length; i++)
            {
                int mirrorIdx = mirrorIndices[i];
                if (MirrorExists(mirrorIdx, mirrorType, player))
                {
                    Projectile targetMirror = Main.projectile[mirrorIdx];
                    Vector2 direction = (targetMirror.Center - player.Center).SafeNormalize(Vector2.UnitX * player.direction);

                    // Spawn projectile with ai0 = i (the slot of the first mirror to hit)
                    Projectile.NewProjectile(source, player.Center, direction * speed, type, damage, knockback, player.whoAmI, ai0: i);

                    return false;
                }
            }

            // Fallback if no mirrors exist
            Projectile.NewProjectile(source, player.Center, velocity, type, damage, knockback, player.whoAmI, ai0: -1);
            return false;
        }
    }
}