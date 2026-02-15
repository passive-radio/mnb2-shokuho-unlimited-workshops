# ShokuhoUnlimitedWorkshop

A Harmony patch mod for [Mount & Blade II: Bannerlord](https://store.steampowered.com/app/261550/Mount__Blade_II_Bannerlord/) that removes the workshop ownership limit imposed by the [Shokuho](https://www.nexusmods.com/mountandblade2bannerlord/mods/8417) mod.

## Problem

Shokuho replaces the vanilla `DefaultWorkshopModel` with its own `ShokuhoWorkshopModel`, which enforces a clan-tier-based workshop limit. Generic workshop limit mods (e.g. UnlimitedWS) only patch the vanilla model and have no effect when Shokuho is active.

## Solution

This mod uses Harmony postfix patches to override two methods in `ShokuhoWorkshopModel`:

- `GetMaxWorkshopCountForClanTier` - Returns 999 regardless of clan tier
- `MaximumWorkshopsPlayerCanHave` - Returns 999

## Requirements

- Bannerlord v1.2.x
- [Shokuho](https://www.nexusmods.com/mountandblade2bannerlord/mods/8417) v1.0.0.7+
- [Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006) v2.2.2+

## Installation

1. Copy the `ShokuhoUnlimitedWorkshop` folder into your `Modules/` directory
2. Enable the mod in the Bannerlord launcher
3. Set the load order **after** Shokuho

## Verification

On game start, the message "Shokuho Unlimited Workshop applied." will appear in the bottom-left corner.

## Development Guide

### Prerequisites

- **Windows 10/11 (64-bit)**
- **[.NET 6.0 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)** or later — needed for `dotnet build` with .NET Framework 4.7.2 targets
- **Mount & Blade II: Bannerlord** installed (Steam version confirmed working)
- **[Bannerlord.Harmony](https://www.nexusmods.com/mountandblade2bannerlord/mods/2006)** mod installed in the game's `Modules/` directory

> Visual Studio is **not** required. The .NET SDK alone is sufficient to build from the command line.

### Setup

1. Clone this repository **directly into** the Bannerlord `Modules/` directory:

   ```
   cd "C:\Program Files (x86)\Steam\steamapps\common\Mount & Blade II Bannerlord\Modules"
   git clone <repository-url> ShokuhoUnlimitedWorkshop
   ```

   The project references game assemblies (`TaleWorlds.*.dll`) and Harmony (`0Harmony.dll`) via relative paths from `Modules/`, so this placement is required.

2. Verify your .NET SDK is installed:

   ```
   dotnet --version
   ```

### Build

```
cd "C:\Program Files (x86)\Steam\steamapps\common\Mount & Blade II Bannerlord\Modules\ShokuhoUnlimitedWorkshop"
dotnet build -c Release
```

The output DLL is written to `bin/Win64_Shipping_Client/ShokuhoUnlimitedWorkshop.dll`.

MSB3270 warnings about processor architecture mismatch (MSIL vs AMD64) are expected and harmless — this is normal for Bannerlord mods.

### Project Structure

```
ShokuhoUnlimitedWorkshop/
├── src/
│   └── SubModule.cs          # Harmony patches
├── SubModule.xml              # Bannerlord module descriptor
├── ShokuhoUnlimitedWorkshop.csproj
└── ShokuhoUnlimitedWorkshop.sln
```

### Reference Paths

The `.csproj` resolves references relative to the `Modules/` directory:

| Assembly | Path |
|---|---|
| `0Harmony.dll` | `../Bannerlord.Harmony/bin/Win64_Shipping_Client/` |
| `TaleWorlds.*.dll` | `../../bin/Win64_Shipping_Client/` |

All references are set to `<Private>false</Private>` so they are not copied to the output directory.
