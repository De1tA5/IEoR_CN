using Terraria.ModLoader;

namespace IEoR_CN.Localizationfix.Thorium
{
    /// <summary>
    /// 补译 RagnarokMod 与 WHummusMultiModBalancing 直接拼接到套装奖励中的英文。
    /// 本模组在它们之后加载，因此可以在这里替换掉它们刚追加的文本。
    /// </summary>
    public class SetBonusLocalization : ModPlayer
    {
        public override bool IsLoadingEnabled(Mod mod)
        {
            return ModLoader.HasMod("RagnarokMod") || ModLoader.HasMod("WHummusMultiModBalancing");
        }

        public override void PostUpdateEquips()
        {
            if (string.IsNullOrEmpty(Player.setBonus))
                return;

            // RagnarokModPlayer.AddStealth 为多套瑟银护甲追加的潜伏值加成，例如 “+115 maximum stealth”。
            Player.setBonus = Player.setBonus.Replace(" maximum stealth", " 最大潜伏值");

            // WHummusMultiModBalancing 为白矮星套装追加的冷却说明。
            Player.setBonus = Player.setBonus.Replace(
                "\nIvory flares can proc on a 1 second cooldown",
                "\n象牙状火焰触发后有1秒冷却时间");
        }
    }
}
