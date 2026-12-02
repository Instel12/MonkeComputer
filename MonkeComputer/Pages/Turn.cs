using GorillaNetworking;
using GorillaTagScripts;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

namespace MonkeComputer.Pages
{
    public class Turn : MonkePage
    {
        // Set this to whatever you want your page to show up as on the side.
        public override string Name => "Turn";

        string Titleilize(string str)
        {
            return char.ToUpper(str[0]) + str.Substring(1);
        }
        public override void OnPageUpdate()
        {
            MonkeComputerManager.SetText($"Choose a turning option below then set the speed with the number keys.\n\n[<color=grey>Option 1</color>] - Snap\n[<color=grey>Option 2</color>] - Smooth\n[<color=grey>Option 3</color>] - None\n\nCurrent mode: {Titleilize(PlayerPrefs.GetString("stickTurning"))}\nCurrent speed: {PlayerPrefs.GetInt("turnFactor")}");
        }

        public override void KeyPressed(string Key)
        {
            if (Key == "option1") GorillaSnapTurn.UpdateAndSaveTurnType("SNAP");
            if (Key == "option2") GorillaSnapTurn.UpdateAndSaveTurnType("SMOOTH");
            if (Key == "option3") GorillaSnapTurn.UpdateAndSaveTurnType("None");

            try
            {
                GorillaSnapTurn.UpdateAndSaveTurnFactor(int.Parse(Key));
            }
            catch { }
        }

        private void SetGroupMapJoin(string groupMap, int groupMapIndex)
        {
            GorillaComputer.instance.groupMapJoin = groupMap;
            GorillaComputer.instance.groupMapJoinIndex = groupMapIndex;
        }
    }
}
