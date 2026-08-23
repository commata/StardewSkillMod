# StardewSkillMod

Initial SMAPI C# project for Stardew Valley skill-mod development.

## Requirements

- Stardew Valley 1.6
- SMAPI
- .NET 6 SDK
- Visual Studio
- `Pathoschild.Stardew.ModBuildConfig` 4.4.0

## Before first build

Open `manifest.json` and replace:

- `"Author": "YourName"`
- `"UniqueID": "YourName.StardewSkillMod"`

with your own mod author/unique ID.

Then restore/build the project:

```powershell
dotnet restore
dotnet build
```

No gameplay or skill logic has been implemented yet.
