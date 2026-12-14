using Microsoft.Xna.Framework;
using Terraria;
using Terraria.DataStructures;
using Terraria.GameContent.Items;
using Terraria.ID;
using Terraria.Localization;
using Terraria.ModLoader;

namespace SecretsOfMana.Items.Weapons.Summon.SoulTormenter
{
    public class SoulTormenter : ModItem
    {
        // public override LocalizedText Tooltip => base.Tooltip.WithFormatArgs(WhipDebuff.TagDamage);
        public override void SetDefaults()
        {
            Item.DefaultToWhip(ModContent.ProjectileType<SoulTormenterProjectile>(), 20, 2, 4);
            Item.rare = ItemRarityID.Green; 
        }

        public override bool Shoot(Player player, EntitySource_ItemUse_WithAmmo source, Vector2 position, Vector2 velocity, int type, int damage, float knockback)
        {
            float swingDirection = 0.6f + (0.4f * Main.rand.NextFloat());

            if (Main.rand.NextBool(3))
            {
                swingDirection *= 2.5f;
            }

            Projectile.NewProjectile(source, position, velocity, type, damage, knockback, player.whoAmI, 0f, swingDirection);
            return false;
        }
     
        public override void AddRecipes()
        {
            Recipe.Create(ModContent.ItemType<SoulTormenter>())
                .AddIngredient(ItemID.DirtBlock)
                .AddTile(TileID.WorkBenches)
                .Register();
        }

        public override bool MeleePrefix() // Gives the whip melee prefixes
        {
            return true;
        }
    }
} 