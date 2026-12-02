using System.Diagnostics.Eventing.Reader;
using GorillaNetworking;
using GorillaTagScripts;
using UnityEngine;

namespace MonkeComputer.Pages
{
    public class Mic : MonkePage
    {
        // Set this to whatever you want your page to show up as on the side.
        public override string Name => "Mic";

        string Titleilize(string str)
        {
            return char.ToUpper(str[0]) + str.Substring(1);
        }

        public override void OnPageUpdate()
        {
            MonkeComputerManager.SetText($"Select your microphone input type\n\n[<color=grey>Option 1</color>] - Open Mic\n[<color=grey>Option 2</color>] - Push to Talk\n[<color=grey>Option 3</color>] - Push to Mute\n\nCurrent mode: {GorillaComputer.instance.pttType}");
        }

        public override void KeyPressed(string Key)
        {
            if (Key == "option1")
            {
                GorillaComputer.instance.pttType = "OPEN MIC";
                PlayerPrefs.SetString("pttType", GorillaComputer.instance.pttType);
                PlayerPrefs.Save();
            }
            if (Key == "option2")
            {
                GorillaComputer.instance.pttType = "PUSH TO TALK";
                PlayerPrefs.SetString("pttType", GorillaComputer.instance.pttType);
                PlayerPrefs.Save();
            }
            if (Key == "option3")
            {
                GorillaComputer.instance.pttType = "PUSH TO MUTE";
                PlayerPrefs.SetString("pttType", GorillaComputer.instance.pttType);
                PlayerPrefs.Save();
            }
        }
    }
}
