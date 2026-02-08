using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using static Furniture;

namespace NoCraftingMinSkill.patches
{
    [HarmonyPatch]
    internal class HardSkillPatch
    {
        [HarmonyPatch(typeof(RecipeInfoUI), nameof(RecipeInfoUI.CheckSkillSoft))]
        [HarmonyPostfix]
        static void RecipeInfoUI_CheckSkillSoft_Postfix(ref bool __result, Recipe recipe, float equipmentquality = 1f)
        {
            if (!__result && recipe != null && recipe.HardMinimumSkill && recipe.MinimumSkill > 0)
            {
                // Rerun the check but without the HardMinimumSkill requirement
                int skill = PlayerStats.instance.GetSkill(recipe.RelevantSkill);
                __result = recipe.MinimumSkill < 0 || recipe.MinimumSkill <= skill || Recipe.CurrentFailChance(recipe.FailChance, recipe.RelevantSkill, equipmentquality, 1f, recipe.MinimumSkill) < 1f;
            }
        }
    }
}
