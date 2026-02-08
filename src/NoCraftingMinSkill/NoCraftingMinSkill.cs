using BepInEx;
using BepInEx.Logging;
using HarmonyLib;
using NoCraftingMinSkill.patches;
using NoCraftingMinSkill.Settings;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace NoCraftingMinSkill;

[BepInPlugin(LCMPluginInfo.PLUGIN_GUID, LCMPluginInfo.PLUGIN_NAME, LCMPluginInfo.PLUGIN_VERSION)]
public class Plugin : BaseUnityPlugin
{
    internal static ManualLogSource Log = null!;
    internal static NoCraftingMinSkill.Settings.Settings Settings = null!;

    public static Plugin? instance;

    private void Awake()
    {
        instance = this;
        Log = Logger;

        Settings = new(Config);

        // Log our awake here so we can see it in LogOutput.txt file
        Log.LogInfo($"Plugin {LCMPluginInfo.PLUGIN_NAME} version {LCMPluginInfo.PLUGIN_VERSION} is loaded!");

        Harmony myHarmony = new(LCMPluginInfo.PLUGIN_GUID);

        if (Settings.RemoveHardCheck.Value)
        {
            myHarmony.PatchAll(typeof(HardSkillPatch));
        }
        if (Settings.RemoveMinSkillCalc.Value)
        {
            myHarmony.PatchAll();
        }
    }

    
}
