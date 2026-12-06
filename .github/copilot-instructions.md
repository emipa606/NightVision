# GitHub Copilot Instructions for NightVision (Continued) Mod

Welcome to the NightVision (Continued) mod for RimWorld. This mod enhances the gameplay by adding night vision and photosensitivity features to your colonists and enemies. Below are the detailed instructions to help you understand the mod's purpose, key features, coding patterns, and integration with XML and Harmony patching. Additionally, suggestions for using GitHub Copilot are provided to streamline your development process.

## Mod Overview and Purpose

The NightVision (Continued) mod updates the original NightVision mod by drumad, focusing on improving night-time combat mechanics in RimWorld. The mod introduces night vision and photosensitivity enhancements to pawns, allowing them to perform better in different lighting conditions. It includes new apparel, bionics, and support for alien races.

## Key Features and Systems

### Night Vision and Photosensitivity
- **Night Vision**: Colonists and enemies move and work at the same speed regardless of darkness. No negative thoughts.
- **Photosensitivity**: Colonists move faster in complete darkness but slower in very bright light. Positive thoughts in darkness, negative thoughts in bright light.
- **Default (vanilla)**: 20% slower in complete darkness, negative thoughts.
- **Dark Vision gene**: An active Biotech Dark Vision gene bypasses the mod's light multipliers, including combat and targeting effects.

### New Apparel
- **Night Vision Goggles**: Provides night vision.
- **Tinted Goggles**: Enhances vision in both darkness and bright light.
- **Advanced Night Vision Helmet**: Offers comprehensive night vision benefits.

### Bionics
- **Night Vision Bionic Eyes**: Adds night vision to bionic eyes.
- **Photosensitivity Eye Implant**: Grants photosensitivity with its own research.

### Customization
- **Headgear Customization**: Add night vision to custom headgear.
- **Bionics Customization**: Adjust the effects of bionics or health conditions on vision.

### New Features in 1.1
- **Light Multiplier Effects**: Affects ranged and melee hit chance, ranged cooldown, melee dodge chance, and sneak attack chance.
- **Enemy Behavior**: Prefers cover in darkness, aggro range affected by vision.
- **New Raid**: Late-game drop pod raid at night, with melee specialists having night vision.

## Coding Patterns and Conventions

### Coding Standards
- Follow RimWorld's coding standards and best practices.
- Use meaningful variable and method names.
- Write clean, modular code with comments explaining complex logic.

### Directory Structure
- **Source Folder**: Contains C# source code files.
- **Defs Folder**: Contains XML definition files.

### Example C# Code
csharp
using System.Linq;
using RimWorld;
using Verse;

namespace NightVision
{
    public class CombatHelpers
    {
        // Adjusts cooldown for ranged attacks based on vision
        public static float RangedCooldownMultiplier(Pawn attacker, Pawn target)
        {
            float attackerGlow = attacker.GetGlowFactor();
            float targetGlow = target.GetGlowFactor();
            return attackerGlow / targetGlow;
        }
    }
}


### Example XML Definition
xml
<ThingDef ParentName="Apparel_NightVisionGoggles" Name="NightVision_TintedGoggles" label="Tinted Goggles">
    <statBases>
        <statDef>StatDefOf.LightMultiplier</statDef>
        <value>1.5</value>
    </statBases>
</ThingDef>


## XML Integration

### XML Files
- **Incidents.xml**: Defines new game incidents.
- **NightVision_Apparel.xml**: Contains definitions for night vision apparel.
- **NightVision_Hediffs.xml**: Defines hediffs related to night vision and photosensitivity.
- **NightVision_Items.xml**: Contains definitions for night vision items.
- **NightVision_Stat.xml**: Defines new or modified stats.

### Adding New Definitions
To add new items or apparel, create new `<ThingDef>` entries in the respective XML files, specifying the parent name, label, and stat bases.

### Modifying Existing Definitions
To modify existing items or apparel, find the corresponding `<ThingDef>` in the XML files and update its properties.

## Harmony Patching

### Harmony Library
The mod uses the Harmony library to patch existing RimWorld code. Ensure that the Harmony library is included in your mod's dependencies.

### Example Patch
csharp
using HarmonyLib;
using RimWorld;
using Verse;

namespace NightVision.Patches
{
    [HarmonyPatch(typeof(Pawn_EquipmentTracker), "AddEquipment")]
    public static class Patch_Pawn_EquipmentTracker_AddEquipment
    {
        public static void Postfix(Pawn_EquipmentTracker __instance, ThingWithComps eq)
        {
            if (eq.def.IsNightVisionApparel())
            {
                __instance.pawn.SetNightVision(true);
            }
        }
    }
}


### Applying Patches
In your mod's `Mod.cs` file, apply patches during the initialization process:
csharp
public class NightVisionMod : Mod
{
    public NightVisionMod(ModContentPack content) : base(content)
    {
        Harmony harmony = new Harmony("Mlie.NightVision");
        harmony.PatchAll(Assembly.GetExecutingAssembly());
    }
}


## Suggestions for Copilot

### Generating C# Code
- Use Copilot to generate method implementations for new features.
- Request code for event handlers or utility methods.
- Ask for suggestions on optimizing existing code.

### Writing XML Definitions
- Generate XML definitions for new items, apparel, or hediffs.
- Modify existing XML definitions using Copilot's suggestions.
- Validate XML syntax and structure.

### Patching RimWorld Code
- Request Harmony patch code for modifying existing RimWorld behavior.
- Generate postfix or prefix patches for specific methods.
- Validate patch logic and ensure compatibility with RimWorld updates.

### Customization and Configurations
- Use Copilot to generate code for customizable settings.
- Request suggestions for implementing new customization options.
- Validate custom configurations and ensure they integrate with existing mod features.

By following these guidelines and utilizing GitHub Copilot effectively, you can enhance the NightVision (Continued) mod and contribute to the RimWorld community. Happy modding!

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

