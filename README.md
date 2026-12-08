# TrickyRing: Economy & Shop Extension

Extension of the TrickyRing base project for the Paeezan technical interview (2026).
It adds a persistent currency, a configurable shop (powerups, player themes, world themes) and in-run powerups
used from a HUD, while keeping the original Splash → Loading → Menu → Game → Game Over loop intact.

> A short architecture note is in [`ArchitectureNote.md`](ArchitectureNote.md).

---

## How to open and play

1. Clone the repository and open it with **Unity 6 (6000.0.58f2)** in Unity Hub.
   (`Library/` and `Temp/` are not committed, so the first import takes a few minutes.)
2. Open `Assets/Scenes/Scene_Splash.unity` and press **Play**.
3. On first launch, enter a player name.

**Android:** the package id is `ir.ziveh.TrickyRing` (min SDK 23). A prebuilt APK is included in the submission zip.
If you build it yourself, note that `Assets/Plugins/Android/settingsTemplate.gradle` lists a few extra Maven mirrors
(plus a `flatDir` entry so the NativeShare AAR resolves). These are only fallbacks; Google and Maven Central are still in the list.

### Playing

| Where | What to do |
|---|---|
| **Game Scene** | Tap/click to swap lanes, collect stars, avoid obstacles (unchanged from the base game). |
| **Game Over** | Your score is converted 1:1 into coins and added to your wallet. The panel shows your coin total. |
| **Shop tab** | Browse by category, tap an item to buy. Tap an owned theme to equip it. |
| **During a run** | Powerup buttons appear on the HUD for every powerup you own. Tap one to use it. |

---

## What was added

### Currency
- Coins are earned from runs (1 coin per point of score) and credited **the moment the ball dies**, so closing the app on the
  Game Over screen does not lose them.
- `WalletManager` owns the balance. `Spend()` returns `bool`; if funds are insufficient it raises `OnNotEnoughMoney`,
  and the shop shows a slide-in pop-up so the failure is visible.
- The shop header and the Game Over panel both update live through events.

### Shop
- Replaces the "Coming Soon" tab. Items are grouped into categories (PowerUp, PlayerTheme, GameTheme).
- Each item button shows its price and a state badge: `Buy`, a powerup count, `Owned` or `Equipped`.
- Contents are driven entirely by JSON, see below.

### Themes
- **Owning is separate from equipping.** Buying unlocks a theme; tapping an owned theme equips it. One player theme
  (ball) and one world theme (ring) can be equipped at a time.
- Each category has a free `default` theme that is always owned.
- `ThemeApplier` (on the ball and ring prefabs) reads the equipped theme at scene start and loads the sprite from
  `Resources/Themes/<Category>_<ThemeId>.png`.
- Included: ball themes `golden_ball`, `blue_ball`; world themes `neon_theme`, `space_world`.

### Powerups
Used by tapping a HUD button during an active run, never from the shop.

| Id | Effect |
|---|---|
| `shield` | Absorbs the next obstacle hit (the obstacle breaks and the run continues). |
| `double_score` | Score multiplier ×2 for 10 seconds. |
| `clear_threats` | Removes all obstacles currently on screen. |

- Counts persist across sessions. The HUD button is only shown when the run is active and you own at least one (or the effect is currently active),
  and is greyed out when it cannot be activated (for example a shield is already up).
- `PowerUpManager` rejects use when no run is active, so powerups cannot be used on Game Over or in menus.
- Any remaining effect is reset when a run ends.

### Save data
Everything is stored through `PlayerPrefsSaveService`:

| Key | Content |
|---|---|
| `WalletBalance` | Coin balance (int). |
| `Inventory` | JSON: owned theme ids, equipped player/world theme, powerup counts. |
| `PlayerName`, `PlayerHighScore` | Existing keys from the base game. |

The high score key was renamed during development (commit `20efecc`), so progress saved by an older build may not carry over.
A JSON snapshot of the player data (including wallet and inventory) is also written to `Application.persistentDataPath/info.json`.

---

## Configuring the shop

`Assets/Resources/Shop/JSONShop.json`:

```json
{
  "Version": 1,
  "Items": [
    { "Version": 1, "ItemId": "shield",      "Category": "PowerUp",     "Price": 1000 },
    { "Version": 1, "ItemId": "golden_ball", "Category": "PlayerTheme", "Price": 2000 },
    { "Version": 1, "ItemId": "neon_theme",  "Category": "GameTheme",   "Price": 3000 }
  ]
}
```

- **Prices:** change `Price`.
- **Order:** the order of items in the file is the display order. Category tabs appear in order of each category's first
  appearance, so reordering the items reorders the sections.
- **Add a theme:** add the entry above and drop a sprite named `<Category>_<ItemId>.png` into `Assets/Resources/Themes/`.
- **Add a powerup:** create a `PowerUpBase` ScriptableObject (`Assets > Create > PowerUps`), set its `Id` to match the JSON `ItemId`,
  add it to `PowerUpCatalog`, and add the item to the JSON. The HUD builds its buttons from the catalog automatically.
- `Version` fields are in place for future migration (`ShopDataManager.migrateOlderVersions`).

---

## Project layout (new or changed code)

```
Assets/
├─ Resources/
│  ├─ Shop/JSONShop.json               shop content
│  └─ Themes/                          theme sprites
├─ ScriptableObjects/
│  ├─ ScriptableObject_PowerUps/       powerup assets + PowerUpCatalog
│  └─ Scriptableobjects_GameEvents/    event channels (wallet, inventory, shop…)
└─ Scripts/
   ├─ WalletManager/                   currency
   ├─ InventoryManager/                owned items, equipped themes, powerup counts
   ├─ ShopManager/                     purchase / equip logic
   ├─ Data/ShopDataManager.cs          loads and versions the shop JSON
   ├─ DataStructure/                   InventoryData, ShopData, ShopItem, PlayerInfo
   ├─ PowerUpManager/                  run-scoped powerup state
   ├─ Script_ScriptableObjects/PowerUps/  PowerUpBase, Shield, DoubleScore, ClearThreats, Catalog
   ├─ PowerUpHud.cs, PowerUpHudButton.cs  in-run HUD
   ├─ GameCore/ThemeApplier.cs         applies equipped themes
   └─ Script_UI/Shop/                  shop UI (manager, item button, category button)
```

---

## Known limitations

- Coins from a run are credited on death, so a run abandoned mid-way (app killed during play) earns nothing.
- Save data lives in `PlayerPrefs` and is not encrypted or tamper-proof.
- Item categories are strings (`"PowerUp"`, `"PlayerTheme"`, `"GameTheme"`) and should become an enum.
- Managers use singletons, matching the base project's style; a service locator would be cleaner.
- The powerup activation flow (`PowerUpBase` ↔ `PowerUpManager`) is functional but is the part I would redesign first.
  See the architecture note.
- `ShopDataManager`'s `HttpApi` source is a stub; only the local JSON is implemented.
- Shop item names show the raw `ItemId` (no localisation or display names yet).

---

## Repository contents

- `README.md`, this file
- `ArchitectureNote.md`, architecture note
- `/ai-log`, prompts and full chats, with an index of which file belongs to which tool
- `/demo`, short screen capture of the game