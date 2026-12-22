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

The full changelog (3 entries) is in the [`changelog/`](changelog/) folder, 10 per file (higher number = newer, latest: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). Per-release summaries: [Releases](../../releases).

# Scrollable Attachments

Turns the long part list of the weapon modding screen into a **window you can scroll with the mouse wheel**, and puts a **yellow border on parts that are better** than the installed one.

**Current target: SPT 5.0**

On SPT 4.1, use the [previous release (v1)](https://github.com/danyhappy564-cmyk/SPTScrollableAttachments-zzap--Bootleg--/releases/tag/v1). Its source is on the [`4.1` branch](https://github.com/danyhappy564-cmyk/SPTScrollableAttachments-zzap--Bootleg--/tree/refs/heads/4.1).

Original: [peinwastaken/SPTScrollableAttachments](https://github.com/peinwastaken/SPTScrollableAttachments). The yellow border was added in this fork.

## How to use

Click a part slot in the weapon modding or preset editing screen and scroll over the list. The weapon behind it does not zoom while the cursor is over the list.

## Settings (F12)

The F12 entries are in Korean.

### 1. 스크롤 (scrolling)

| Setting | Default | Meaning |
|---|---|---|
| 스크롤 기능 사용 (enable) | on | Off: the normal list of the game |
| 스크롤 속도 (speed) | 32 | Distance per wheel step |
| 목록 열 개수 (columns) | 6 | Slots per row |
| 목록 높이 (height) | 420 | Height of the list window |

### 2. 더 좋은 부착물 표시 (better parts)

| Setting | Default | Meaning |
|---|---|---|
| 더 좋은 부착물 테두리 표시 (show border) | on | The whole border feature |
| 비교: 에르고 (ergonomics) | on | Higher is better |
| 비교: 반동 (recoil) | on | Lower is better |
| 비교: 정확도 (accuracy) | off | Higher is better |
| 비교: 무게 (weight) | off | Lighter is better |
| 판정 방식 (rule) | NoneWorse | `NoneWorse`: nothing enabled gets worse and at least one improves. `AnyBetter`: at least one improves |
| 테두리 색 (color) | yellow | |
| 테두리 두께 (thickness) | 2 | 1 to 6 |

Only the values of the part itself are compared, not the parts mounted on it. An empty slot is compared with having nothing installed.

## Install

Extract `ScrollableAttachments-2.0.0.zip` into the SPT folder. It is a single client plugin.

`BepInEx/plugins/ScrollableAttachments/ScrollableAttachments.dll`

## Build

```
dotnet build ScrollableAttachments.sln -c Release
```

Creates `release/ScrollableAttachments-<version>.zip`. No game install needed.
