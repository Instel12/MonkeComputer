using GorillaNetworking;
using Photon.Pun;
using UnityEngine;

namespace MonkeComputer.Pages
{
    public class Info : MonkePage
    {
        public override string Name => "Info";

        public override void KeyPressed(string Key)
        {
            if (Key == "enter")
            {
                showing = true;
            }
        }

        public override void OnPageSet()
        {
            showing = false;
        }

        bool showing;
        public override void OnPageUpdate()
        {
            if (showing)
            {
                MonkeComputerManager.SetText($"Game version: {Application.version}\nMonke Computer Version: {PluginInfo.Version}\n\nPlayer ID: {NetworkSystem.Instance.GetMyUserID()}");
            }
            else
            {
                MonkeComputerManager.SetText("Press enter to display support information.\n<color=red>Do not share this information with others!</color>");
            }
        }
    }
}
