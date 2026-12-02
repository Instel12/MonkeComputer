using HarmonyLib;

namespace MonkeComputer.Patches
{
    // this is bullshit but it wont do it itself
    [HarmonyPatch(typeof(ControllerInputPoller), nameof(ControllerInputPoller.LateUpdate))]
    class UpdatePatch
    {
        static void Prefix()
        {
            MonkeComputerManager.Update();
        }
    }
}
