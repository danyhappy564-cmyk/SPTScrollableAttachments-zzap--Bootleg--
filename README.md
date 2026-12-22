<p align="center">
  <a href="README.md"><img alt="한국어 (현재 문서)" src="https://img.shields.io/badge/%ED%95%9C%EA%B5%AD%EC%96%B4-%ED%98%84%EC%9E%AC%20%EB%AC%B8%EC%84%9C-1f6feb?style=for-the-badge"></a>
  <a href="README.en.md"><img alt="English" src="https://img.shields.io/badge/English-Read%20in%20English-6e7681?style=for-the-badge"></a>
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

## 변경 이력

전체 변경 이력 3개는 [`changelog/`](changelog/) 폴더에 10개씩 나눠 있습니다 (번호가 클수록 최신, 최신 파일: [`CHANGELOG-001.md`](changelog/CHANGELOG-001.md)). 릴리즈별 요약은 [Releases](../../releases).

# Scrollable Attachments

무기 개조 화면의 긴 부품 목록을 **휠로 굴려 볼 수 있는 창**으로 바꾸고, 지금 달린 것보다 **좋은 부품에 노란 테두리**를 둘러 주는 모드입니다.

**현재 기준 SPT 5.0**

SPT 4.1을 쓰시면 [이전 판(v1)](https://github.com/danyhappy564-cmyk/SPTScrollableAttachments-zzap--Bootleg--/releases/tag/v1)을 받으십시오. 소스는 [`4.1` 브랜치](https://github.com/danyhappy564-cmyk/SPTScrollableAttachments-zzap--Bootleg--/tree/refs/heads/4.1)에 있습니다.

원작: [peinwastaken/SPTScrollableAttachments](https://github.com/peinwastaken/SPTScrollableAttachments). 노란 테두리 기능은 이 포크에서 넣은 것입니다.

## 쓰는 법

무기 개조 화면이나 프리셋 편집 화면에서 부품 칸을 누르고 목록 위에서 휠을 굴립니다. 목록 위에서는 뒤의 무기가 확대되지 않습니다.

## 설정 (F12)

### 1. 스크롤

| 항목 | 기본 | 뜻 |
|---|---|---|
| 스크롤 기능 사용 | 켜짐 | 끄면 게임 원래 목록 |
| 스크롤 속도 | 32 | 휠 한 칸에 움직이는 거리 |
| 목록 열 개수 | 6 | 한 줄에 보이는 칸 수 |
| 목록 높이 | 420 | 목록 창의 높이 |

### 2. 더 좋은 부착물 표시

| 항목 | 기본 | 뜻 |
|---|---|---|
| 더 좋은 부착물 테두리 표시 | 켜짐 | 테두리 기능 전체 |
| 비교: 에르고(인체공학) | 켜짐 | 높을수록 좋음 |
| 비교: 반동 | 켜짐 | 낮을수록 좋음 |
| 비교: 정확도 | 꺼짐 | 높을수록 좋음 |
| 비교: 무게 | 꺼짐 | 가벼울수록 좋음 |
| 판정 방식 | NoneWorse | `NoneWorse`는 켠 기준이 하나도 나빠지지 않고 하나 이상 좋아질 때, `AnyBetter`는 하나라도 좋아질 때 |
| 테두리 색 | 노란색 | |
| 테두리 두께 | 2 | 1~6 |

부품 자체의 값만 비교합니다. 그 부품에 또 달리는 부품은 계산하지 않습니다. 빈 칸은 아무것도 안 단 상태와 비교합니다.

## 설치

`ScrollableAttachments-2.0.0.zip`을 SPT 폴더에 풉니다. 클라 모드 하나뿐입니다.

`BepInEx/plugins/ScrollableAttachments/ScrollableAttachments.dll`

## 빌드

```
dotnet build ScrollableAttachments.sln -c Release
```

`release/ScrollableAttachments-<버전>.zip`이 만들어집니다. 게임 설치 없이 빌드됩니다.
