using GorillaNetworking;
using HarmonyLib;

namespace MonkeComputer.Patches
{
    [HarmonyPatch(typeof(GorillaComputer), nameof(GorillaComputer.PressButton))]
    class KeyPatch
    {
        static bool Prefix(GorillaKeyboardBindings buttonPressed)
        {
            MonkeComputerManager.KeyPress(buttonPressed);

            return false;
        }
    }
}