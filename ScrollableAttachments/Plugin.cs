using AttachmentScrolling.Config;
using BepInEx;
using AttachmentScrolling.Components;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Il2CppInterop.Runtime.Injection;

namespace AttachmentScrolling;

[BepInPlugin("com.pein.attachmentscrolling", "ScrollableAttachments", "2.0.0")]
public class Plugin : BasePlugin
{
    internal static ManualLogSource Logger;

    public override void Load()
    {
        Logger = Log;

        // 게임 화면 오브젝트에 붙일 컴포넌트는 먼저 게임 쪽에 등록해야 한다
        ClassInjector.RegisterTypeInIl2Cpp<AttachmentScrollComponent>();
        ClassInjector.RegisterTypeInIl2Cpp<BetterAttachmentBorder>();

        // 설정을 먼저 만든다 — 패치가 켜지는 순간부터 설정값을 읽기 때문
        GeneralConfig.Initialize(Config);

        var patchManager = new PatchManager(this, true);
        patchManager.EnablePatches();
    }
}
