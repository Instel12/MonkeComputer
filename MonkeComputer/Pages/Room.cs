using GorillaNetworking;
using Photon.Pun;

namespace MonkeComputer.Pages
{
    public class Room : MonkePage
    {
        public override string Name => "Room";

        public override void KeyPressed(string Key)
        {
            if (!MonkeComputerManager.IsFunction(Key))
            {
                roomToJoin += Key;
            }
            else
            {
                if (Key == "delete") roomToJoin = roomToJoin.Substring(0, roomToJoin.Length - 1);
                if (Key == "enter") PhotonNetworkController.Instance.AttemptToAutoJoinSpecificRoom(roomToJoin, JoinType.Solo);
                if (Key == "option1") NetworkSystem.Instance.ReturnToSinglePlayer();
            }
        }

        string roomToJoin;
        public override void OnPageUpdate()
        {
            string currentRoom = NetworkSystem.Instance.InRoom ? PhotonNetwork.CurrentRoom.Name : "- Not in room -";

            MonkeComputerManager.SetText($"Type in a room name and press enter to join that room. Press option 1 to leave the current room.\n\nCurrent room: {currentRoom}\nRoom to join: {roomToJoin}");
        }
    }
}
