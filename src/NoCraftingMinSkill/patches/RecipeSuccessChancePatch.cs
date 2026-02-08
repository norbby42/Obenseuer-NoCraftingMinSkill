using HarmonyLib;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace NoCraftingMinSkill.patches
{
    [HarmonyPatch]
    internal class RecipeSuccessChancePatch
    {
        [HarmonyPatch(typeof(Recipe), nameof(Recipe.CurrentFailChance), new Type[] {typeof(float), typeof(PlayerStats.PlayerSkillType), typeof(float), typeof(float), typeof(int) })]
        [HarmonyPrefix]
        static void Recipe_CurrentFailChance_Prefix(float failChance, PlayerStats.PlayerSkillType skillType, float equipmentQuality, float recipeSkillFactor, ref int minimumskill)
        {
            float skillWithEffects = PlayerStats.instance.GetSkillWithEffects(skillType);
            if (minimumskill > skillWithEffects)
            {
                Plugin.Log.LogInfo($"Reducing minimumskill from {minimumskill} to {(int)skillWithEffects}");
                minimumskill = (int)skillWithEffects;
                
            }
        }
    }
}
