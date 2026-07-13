# Real Chess 3D — Reconstructed Unity Project

A clean, organized reconstruction of the **Real Chess 3D** mobile game (com.eivaagames.RealChess3DFree v1.35),
based on complete reverse engineering analysis.

## What This Is

This project is a **smart reconstruction** — not a blind copy, not a from-scratch rewrite.
We took the working chess engine from the reverse engineering artifacts, organized the original
God class (`MainScript`) into 12 focused controllers, and stripped out ads/IAP/online features.

## Quick Start

1. Open Unity Hub
2. Add project: point to the `chess-3d-game/` folder
3. Unity version: 2022.3 LTS or Unity 6
4. Open `Assets/Scenes/Main.unity` (to be created in Phase 5)
5. Press Play

## Project Structure

```
Assets/Scripts/
├── Chess/           # Pure chess logic (no Unity deps)
├── Game/            # Game-level controllers
├── Board/           # 3D piece management
├── UI/              # UI panels and notifications
├── Camera/          # 3D camera orbit/zoom
├── Animation/       # Piece movement animation
├── Audio/           # Music and SFX
├── Indicators/      # Move/check/danger indicators
├── Tutorial/        # 16 chess tutorials
├── Settings/        # Game settings and cosmetics
├── Save/            # Save/load system
└── Ads/             # Ad service (stubbed)
```

## Features

- ✅ Complete chess engine (alpha-beta + quiescence + PST evaluation)
- ✅ 0x88 board representation
- ✅ FEN parsing + CAN notation
- ✅ Castling, en passant, pawn promotion
- ✅ 4 AI difficulty levels (Easy → Expert)
- ✅ Curated opening book (15 popular openings)
- ✅ 16 interactive tutorials
- ✅ 3 piece sets × 4 board borders × 3 checker patterns
- ✅ 11 player avatars
- ✅ Save/load (3 slots)
- ✅ Camera: 3D orbit + 2D top-down + lock
- ✅ Move indicators (selection, possible moves, captures, check, danger)
- ✅ Undo (limited to 2 per game)
- ✅ Turn timer

## What's Different from the Original

| Aspect | Original | Reconstruction |
|---|---|---|
| Code organization | God class (100+ fields) | 12 focused controllers |
| Board representation | Mailbox 10x12 | 0x88 |
| Serialization | BinaryFormatter | JSON |
| Ads | Hardcoded AdMob | IAdService + NullAdService (no ads) |
| IAP | Full implementation | Removed |
| Online multiplayer | NetworkScript | Removed (would need server) |

## Documentation

- [`docs/ARCHITECTURE.md`](docs/ARCHITECTURE.md) — Architectural analysis and blueprint
- [`docs/RECONSTRUCTION_NOTES.md`](docs/RECONSTRUCTION_NOTES.md) — Decision log for every component
- [`reference/`](reference/) — Original RE artifacts (obfuscation map, dump, Ghidra output, scene data)

## Credits

- **Original game**: Eivaa Games (Real Chess 3D v1.35)
- **Reverse engineering**: mohamedsamysaadoun/chess-3d-re
- **Reconstruction**: This project

## License

MIT (see LICENSE)
