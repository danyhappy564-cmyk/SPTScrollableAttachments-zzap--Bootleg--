<p align="center">
  <a href="README.md"><img alt="한국어" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%95%9C%EA%B5%AD%EC%96%B4%EB%A1%9C%20%EB%B3%B4%EA%B8%B0-6e7681?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English (this page)" src="https://img.shields.io/badge/English-This%20page-1f6feb?style=for-the-badge"></a>
</p>



### ⚠️ IMPORTANT NOTICE / DISCLAIMER

- **Original Author:** peinwastaken (pein)
- **Original Repository:** SPTScrollableAttachments
- **Original Link:** https://github.com/peinwastaken/SPTScrollableAttachments
- **License:** No license file in the original repository (all rights reserved by the original author)

1. **Reflection & Take-Downs:** I deeply reflect on the ECOT incident. As an AI-assisted "vibe coder," I will immediately delete files if the original authors ask.
2. **No Re-Distribution:** These ported builds are unverified, temporary fixes. Please do NOT re-upload or share them anywhere else.
3. **Do Not Pester Original Authors:** Never report bugs or pester original modders regarding issues from my unofficial ports.
4. **Full Credit & Respect:** I will always credit original creators on GitHub and prioritize their decisions above all else.
5. **Support Original Creators:** Instead of using my ports, please visit the original authors' Forge pages to leave kind words or tips.

---

## Changelog

The full changelog (2 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

## What this mod does

- Makes the **attachment-selection list scrollable** on weapon-modding/preset-editing screens (upstream feature). Scrolling over the list does not also zoom the weapon preview behind it.
- **(Added)** Marks attachments better than the installed one with a **yellow border**.

## Installation

1. Extract `Dist/ScrollableAttachments-SPT4.1-v1.2.0.zip` into `E:\SPT 4.1`
   → `E:\SPT 4.1\BepInEx\plugins\ScrollableAttachments\ScrollableAttachments.dll`
2. Launch the game and configure in F12 BepInEx Configuration Manager → `ScrollableAttachments`

## F12 BepInEx Configuration Manager settings

### 1. 스크롤 (Scrolling)

| Setting | Default | Description |
|---|---|---|
| 스크롤 기능 사용 (Enable scrolling) | On | Off restores the original game list |
| 스크롤 속도 (Scroll speed) | 32 | Movement per wheel notch |
| 목록 열 개수 (List columns) | 6 | Slots per row |
| 목록 높이 (List height) | 420 | List window height |

### 2. 더 좋은 부착물 표시 (Highlight better attachments)

| Setting | Default | Description |
|---|---|---|
| 더 좋은 부착물 테두리 표시 (Highlight better attachments) | On | Master border toggle |
| 비교: 에르고(인체공학) (Compare: ergonomics) | On | Higher is better |
| 비교: 반동 (Compare: recoil) | On | Lower (more negative) is better |
| 비교: 정확도 (Compare: accuracy) | Off | Higher is better |
| 비교: 무게 (Compare: weight) | Off | Lighter is better (attachment's own weight only) |
| 판정 방식 (Comparison mode) | NoneWorse | NoneWorse = no enabled criterion is worse and at least one is better / AnyBetter = any one is better |
| 테두리 색 (Border color) | Yellow | |
| 테두리 두께 (Border thickness) | 2 | 1~6 pixels |

**Comparison notes**
- Empty slots compare against nothing installed (all zeros). For example, an empty foregrip slot highlights grips with positive ergonomics and no recoil increase.
- Compares **only the attachment's own stats**, excluding child attachments (e.g. a foregrip on a handguard).
- Does not highlight the same attachment already installed.

## Building (for developers)

- `SPTPath` in `Directory.Build.props` is set to `E:\SPT 4.1`. Change it there if yours differs.
- `dotnet build -c Release` → copies the DLL to `E:\SPT 4.1\BepInEx\plugins\ScrollableAttachments` and creates a zip in `Dist/`.
- References: `Assembly-CSharp`/`Comfort`/`Sirenix.Serialization`/`UnityEngine.UI` from `EscapeFromTarkov_Data\Managed`; `BepInEx`/`0Harmony` from `BepInEx\core`; `BepInEx\plugins\spt\spt-reflection.dll`.
- Building against a fake (1.0.0.0) `spt-reflection.dll` creates a DLL rejected by the launcher, so the build explicitly fails for it.

## Checks needed (in-game testing)

Only compilation against real 4.1 game assemblies was verified in the container. Please check the following in game.

1. Yellow borders fit the slot edges when opening the modding-screen list
2. The list returns to its normal layout after toggling scrolling in F12
3. No yellow borders remain on inventory/stash slots after closing the list
4. `BepInEx\LogOutput.log` contains `[Highlight] first apply:` / `[Scroll] enabled`

