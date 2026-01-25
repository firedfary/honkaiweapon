using Microsoft.Xna.Framework;
using Terraria;
using Terraria.ID;
using Terraria.ModLoader;

namespace honkaiweapon.Projectiles
{
    public class StarEnergy : ModProjectile
    {
        // public override void SetStaticDefaults()
        // {
        //     DisplayName.SetDefault("星穹能量");
        // }

        public override void SetDefaults()
        {
            Projectile.width = 16;
            Projectile.height = 16;
            Projectile.aiStyle = ProjAIStyleID.Arrow; // 使用箭矢AI
            Projectile.friendly = true;
            Projectile.hostile = false;
            Projectile.DamageType = DamageClass.Melee;
            Projectile.penetrate = 3; // 穿透数量
            Projectile.timeLeft = 300; // 存在时间（帧）
            Projectile.light = 0.8f; // 发光
            Projectile.ignoreWater = true;
            Projectile.tileCollide = true;
            AIType = ProjectileID.WoodenArrowFriendly;
        }

        public override void AI()
        {
            // 粒子效果
            if (Main.rand.NextBool(3))
            {
                Dust dust = Dust.NewDustDirect(Projectile.position, Projectile.width, Projectile.height, DustID.YellowStarDust);
                dust.noGravity = true;
                dust.scale = 1.2f;
            }
        }

        // public override void OnHitNPC(NPC target, NPC.HitInfo hit)
        // {
        //     // 击中敌人时效果
        //     target.AddBuff(BuffID.OnFire, 180);
        // }
    }
}