using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GorillaNetworking;

namespace MonkeComputer.Pages
{
    class Queue : MonkePage
    {
        public override string Name => "Queue";
        public override void OnPageUpdate()
        {
            string compColor = GorillaComputer.instance.allowedInCompetitive ? "white" : "grey";
            MonkeComputerManager.SetText($"Press the key for the queue you would like to select:\n\n[<color=grey>Option 1</color>] - Default\n[<color=grey>Option 2</color>] - Minigames\n<color={compColor}>[<color=grey>Option 3</color>] - Competitive</color>\n\nCurrent queue: {GorillaComputer.instance.currentQueue}");
        }

        public override void KeyPressed(string Key)
        {
            if (Key == "option1") GorillaComputer.instance.currentQueue = "DEFAULT";
            if (Key == "option2") GorillaComputer.instance.currentQueue = "MINIGAMES";
            if (Key == "option3" && GorillaComputer.instance.allowedInCompetitive) GorillaComputer.instance.currentQueue = "COMPETITIVE";
        }
    }
}
