using BepInEx.Configuration;
using System.Collections.Generic;

namespace NoCraftingMinSkill.Settings;

public class Settings(ConfigFile config)
{
    public ConfigEntry<bool> RemoveHardCheck = config.Bind<bool>("Tweaks", "RemoveHardCheck", true, "Remove the check on 'HardMinimumSkill' in recipes.  This is the check that prevents crafting a skill 2 recipe unless you have 2 skill.");
    public ConfigEntry<bool> RemoveMinSkillCalc = config.Bind<bool>("Tweaks", "MinSkillDoesntAffectFailChance", true, "Remove the effect that a recipe's 'MinimumSkill' has on recipe fail chance.");
}
