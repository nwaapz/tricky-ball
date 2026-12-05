# Project Change Summary

## Save System

- Replaced runtime `PlayerPrefs` saving with a typed `PlayerSaveData` model.
- Added JSON serialization to `Application.persistentDataPath/player-save.json`.
- Organized save data into partial model files for identity, progress, leaderboard, and coins.

## Coins and Score Settings

- Added persistent player coin balance.
- Added coin rewards when a run ends by obstacle death.
- Prevented duplicate rewards for the same run.
- Added configurable score-to-coin rates and score milestone bonuses.
- Added A/B reward variants such as `Control` and `HighReward`.
- Added the Unity editor tool: `Tools → Score Settings`.

## UI and Gameplay

- Added earned-coin and total-coin display support.
- Added a game-over currency frame with configurable fade-in/fade-out animation.
- Added a timed power-up fill bar that depletes while a power is active.
- Added a shield border visual around the ball while the shield is active.

## Verification

- Runtime and editor projects build successfully with zero errors.
