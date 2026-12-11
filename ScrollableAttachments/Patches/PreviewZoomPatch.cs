using AttachmentScrolling.Components;
using EFT.UI.WeaponModding;
using HarmonyLib;
using System.Reflection;

namespace AttachmentScrolling.Patches;

// 스크롤 켜진 드롭다운 위에서 휠을 굴리면, 뒤의 무기 미리보기가 같이 확대되지 않게 막는다
public class PreviewZoomPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(WeaponPreview), nameof(WeaponPreview.Zoom));
    }

    [PatchPrefix]
    private static bool PatchPrefix()
    {
        return !AttachmentScrollComponent.HoveringDropdown;
    }
}
