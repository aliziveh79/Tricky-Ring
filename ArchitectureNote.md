# Architecture Note

## Overview

The implementation extends the supplied TrickyRing project and preserves its existing scene/gameplay flow. The economy is divided into wallet, shop, and inventory responsibilities. Power-up definitions are separate from their runtime effects and inventory counts.

## Main components and data flow

- **`WalletManager`** owns the coin balance, persists it through `PlayerPrefsSaveService`, and exposes `Spend(int)` as a success/failure operation. ScriptableObject events notify the UI of balance changes and insufficient funds. `BallController` awards the run score when the player dies.
- **`ShopDataManager`** loads versioned `ShopData`/`ShopItem` records from `Resources/Shop/JSONShop.json` and signals when loading is complete. The HTTP source is a placeholder; the delivered build uses local JSON.
- **Shop UI (`ShopUIManager`, `ShopItemButton`, `ShopCategoryButton`)** creates its controls from the loaded catalogue. Selecting an item raises a `ShopItemEvent`; UI buttons do not own purchase logic.
- **`ShopManager`** handles the purchase request. An already-owned theme is equipped without another charge; otherwise the manager spends currency and adds the purchased theme or power-up to inventory.
- **`InventoryManager`** owns theme IDs, equipped player/world theme IDs, and power-up stacks. It provides operations for ownership, equipping, adding charges, consuming charges, and reading counts.
- **`PowerUpManager`** validates run state and inventory, consumes a charge, and activates a `PowerUpBase` ScriptableObject. `PowerUpCatalog` supplies the HUD definitions. The three effects are one-hit shield, timed score multiplier, and clearing current threats. `BallController` applies the multiplier and checks shield protection; `ObstacleManager` performs threat removal.
- **`ThemeApplier`** reads the equipped theme ID and loads its sprite from `Resources/Themes`.

ScriptableObject event assets connect several UI and manager components without requiring direct references between every participant. The power-up manager uses a C# `StateChanged` event to refresh HUD buttons.

## Persistence

`PlayerPrefsSaveService` wraps `PlayerPrefs`. The wallet is stored as an integer and inventory as a JSON string; writes call `PlayerPrefs.Save()`. The save service also triggers `PlayerDataJsonExporter`, which writes an `info.json` snapshot under `Application.persistentDataPath`.

## Trade-offs and next steps

The implementation prioritizes fitting the supplied codebase over introducing a new service or dependency-injection framework. Wallet, inventory, and shop managers retain singleton access to match the existing project style; the wallet comment identifies a service locator or similar pattern as a possible future replacement. Shop categories are strings, and each shop item button listens to the shared inventory-updated event. These choices are manageable for the current catalogue but should be revisited as it grows.

The power-up ScriptableObject/manager boundary is intentionally simple and is identified in code comments as a candidate for redesign. JSON version fields and migration entry points exist, but historical migrations are not implemented. Remote shop loading, selling, centralized popup handling, and more granular UI refreshes are also future work.
