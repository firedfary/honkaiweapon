using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace honkaiweapon.Items
{
    public class StarofDestiny : ModItem
    {
        // public override void SetStaticDefaults()
        // {
        //     // 显示名称和描述
        //     DisplayName.SetDefault("星穹撕裂");
        //     Tooltip.SetDefault("来自崩坏3的武器\n挥舞时发射星穹能量");
        // }

        public override void SetDefaults()
        {
            // 武器属性
            Item.damage = 85; // 伤害
            Item.DamageType = DamageClass.Melee; // 近战武器
            Item.width = 64; // 宽度（像素）
            Item.height = 64; // 高度
            Item.useTime = 25; // 使用间隔
            Item.useAnimation = 25; // 动画时间
            Item.useStyle = ItemUseStyleID.Swing; // 挥动样式
            Item.knockBack = 6; // 击退
            Item.value = Item.buyPrice(gold: 10); // 价值
            Item.rare = ItemRarityID.Pink; // 稀有度
            Item.UseSound = SoundID.Item1; // 使用音效
            Item.autoReuse = true; // 自动连击
            // Item.shoot = ModContent.ProjectileType<Projectiles.StarEnergy>(); // 发射弹幕
            Item.shootSpeed = 12f; // 弹幕速度
        }

        public override void AddRecipes()
        {
            // 合成配方
            Recipe recipe = CreateRecipe();
            recipe.AddIngredient(ItemID.StoneBlock, 15);
            // recipe.AddIngredient(ItemID.SoulofLight, 10);
            recipe.AddTile(TileID.WorkBenches);
            recipe.Register();
        }
    }
}