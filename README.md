# AcceptRules – SCP:SL LabAPI Plugin

A standard template for a **SCP: Secret Laboratory** plugin based on **LabAPI**.
Players must accept the server rules before they are allowed to play.

## Features

- **Non-verified** players are set to **Tutorial** and held inside a tower
  (teleported to a fixed position).
- A **3D info text** (TextToy) inside the tower explains: read the rules via
  `ESC → Server Info` and accept them with `.acceptrules`.
- If the role tries to change (round start, admin, another plugin), it is
  automatically **reset to Tutorial** and the player is teleported back into the tower.
- On acceptance the player is set to **Spectator** and takes part in the game normally.
- **Who must accept?** UserIds ending with `@steam` or `@discord`.
  `@northwood` (staff) is exempt.
- Verified IDs are stored **persistently** as JSON:
  `.../LabAPI/configs/AcceptRules_verified_ids.json`
  ```json
  [
    {
      "id": "76561199...@steam",
      "accepted": true,
      "acceptedAt": "2026-07-24T19:00:00Z",
      "rulesVersion": "1.0"
    }
  ]
  ```
- Via `rules_version` in the config you can invalidate everyone's acceptance –
  change the version and all players must accept again.
- Fully configurable via `config.yml` (positions, text, domains …).

## Project structure

```
SCPSL Accept Rules/             # <- git repository root (.gitignore lives here)
├── .gitignore
├── README.md
├── libs/                       # game DLLs (NOT committed - see below)
└── AcceptRules/
    ├── AcceptRules.csproj       # Project & reference definition (net48)
    ├── Plugin.cs                # Entry point: Enable() / Disable(), metadata
    ├── Config.cs                # Configuration (becomes config.yml)
    ├── Commands/
    │   └── AcceptRulesCommand.cs   # Client command ".acceptrules"
    ├── Handlers/
    │   └── EventHandlers.cs        # Reacts to Joined / ChangingRole / ChangedRole
    └── Features/
        ├── VerifiedStore.cs        # Persistent storage (JSON) of verified IDs
        ├── VerifiedRecord.cs       # One entry: id / accepted / acceptedAt / rulesVersion
        ├── MiniJson.cs             # Small JSON parser/writer (no external dependency)
        └── PositionConfig.cs       # Serializable position (x/y/z) for the config.yml
```

## How it works

1. A player joins. If their UserId ends with `@steam`/`@discord` and they are not
   yet verified, they are set to **Tutorial** and teleported into the tower
   (`tower_spawn_position`).
2. They see a broadcast and the 3D text in the tower.
3. As long as they do not accept, they stay there – every role change is reset to Tutorial.
4. When they type `.acceptrules`, their ID is stored and they become **Spectator** →
   they play normally from the next wave on.

## Dependencies (`libs/` folder)

The project references game DLLs from a `libs/` folder next to `AcceptRules/`.
These DLLs are **not** included in the repository (they are copyrighted by
Northwood and must not be redistributed). After cloning, create the folder and
copy the required DLLs into it from your own installation:

```
<Steam>/steamapps/common/SCP Secret Laboratory Dedicated Server/SCPSL_Data/Managed/
```

(or the `Managed` folder of the normal game). Referenced DLLs include:
`LabApi.dll`, `Assembly-CSharp.dll`, `Assembly-CSharp-firstpass.dll`,
`CommandSystem.Core.dll`, `NorthwoodLib.dll`, `Mirror.dll`,
`UnityEngine.CoreModule.dll`, `YamlDotNet.dll`. (See `AcceptRules.csproj` for the
full list.)

## Building

Requirement: .NET SDK. The game DLLs must be present in the `libs/` folder (see above).

```bash
dotnet build AcceptRules/AcceptRules.csproj -c Release
```

The resulting file is then located at:
`AcceptRules/bin/Release/AcceptRules.dll`

## Installation

Copy `AcceptRules.dll` into your server's plugin folder:

```
%AppData%/SCP Secret Laboratory/LabAPI/plugins/<Port>/
```

(On Linux: `~/.config/SCP Secret Laboratory/LabAPI/plugins/<Port>/`)

On first start a `config.yml` is generated automatically in
`.../LabAPI/configs/<Port>/AcceptRules/`.

## Configuration (excerpt)

| Option | Meaning |
| --- | --- |
| `is_enabled` | Plugin on/off. |
| `verification_domains` | UserId suffixes that must accept (default: `@steam`, `@discord`). |
| `rules_version` | Change to force everyone to re-accept. |
| `accept_command` | The command to accept (without the dot). |
| `tower_spawn_position` | Position in the tower (x/y/z) players are placed at. |
| `tower_text_position` | Position of the 3D info text. |
| `tower_text_rotation` | Rotation of the text (Euler x/y/z in degrees) – turn it towards the player. |
| `tower_text` | The text in the tower. `{command}` is replaced. |
| `tower_text_size` | Width/height of the text area in **TMP units** (wrapping, not meters!). Too small → characters wrap individually. |
| `tower_text_scale` | **Physical size** of the text in the world. Scale 1 = huge; make it smaller (e.g. 0.05–0.25). |
| `join_broadcast` | Broadcast on join. `{command}` is replaced. |

## Customizing

- Change **author/version** in `Plugin.cs` (`Author`, `Version`).
- You can add more events in `Handlers/EventHandlers.cs` and (un)subscribe them
  in `Plugin.Enable()` / `Plugin.Disable()`.
