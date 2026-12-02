using GorillaNetworking;
using GorillaTagScripts;
using UnityEngine;

namespace MonkeComputer.Pages
{
    public class Group : MonkePage
    {
        // Set this to whatever you want your page to show up as on the side.
        public override string Name => "Group";

        public override void OnPageSet()
        {
            SetGroupMapJoin(GorillaComputer.instance.allowedMapsToJoin[currentMapIndex], currentMapIndex);
        }

        string Titleilize(string str)
        {
            return char.ToUpper(str[0]) + str.Substring(1);
        }

        int currentMapIndex = 0;
        public override void OnPageUpdate()
        {
            string maps = "";
            string warning = FriendshipGroupDetection.Instance.IsPartyWithinCollider(GorillaComputer.instance.friendJoinCollider) ? "<color=red>Your party is not here!</color>" : "";

            for (int i = 0; i < GorillaComputer.instance.allowedMapsToJoin.Length; i++)
            {
                string color = currentMapIndex == i ? "white" : "grey";
                
                maps += $"[<color={color}>{Titleilize(GorillaComputer.instance.allowedMapsToJoin[i])}</color>] ";
            }

            MonkeComputerManager.SetText($"Group allows you and your party to join a public room together. Press option 1 to change the map and press enter to join.\n\n{maps}\n\n{warning}");
        }

        public override void KeyPressed(string Key)
        {
            if (Key == "option1")
            {
                currentMapIndex++;
                if (currentMapIndex >= GorillaComputer.instance.allowedMapsToJoin.Length) currentMapIndex = 0;
                SetGroupMapJoin(GorillaComputer.instance.allowedMapsToJoin[currentMapIndex], currentMapIndex);
            }
            if (Key == "enter")
            {
                GorillaComputer.instance.OnGroupJoinButtonPress(Mathf.Min(GorillaComputer.instance.allowedMapsToJoin.Length - 1, GorillaComputer.instance.groupMapJoinIndex), GorillaComputer.instance.friendJoinCollider);
            }
        }

        private void SetGroupMapJoin(string groupMap, int groupMapIndex)
        {
            GorillaComputer.instance.groupMapJoin = groupMap;
            GorillaComputer.instance.groupMapJoinIndex = groupMapIndex;
        }
    }
}
