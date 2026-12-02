using GorillaNetworking;
using Photon.Pun;
using UnityEngine;

namespace MonkeComputer.Pages
{
    public class Name_ : MonkePage
    {
        public override string Name => "Name";

        float Delay = 0;

        public override void KeyPressed(string Key)
        {
            if (!MonkeComputerManager.IsFunction(Key))
            {
                newName += Key;
            }
            else
            {
                if (Key == "delete") newName = newName.Substring(0, newName.Length - 1);
                if (Key == "enter")
                {
                    try
                    {
                        if (GorillaComputer.instance.friendJoinCollider.playerIDsCurrentlyTouching.Contains(PhotonNetwork.LocalPlayer.UserId) && CosmeticWardrobeProximityDetector.IsUserNearWardrobe(PhotonNetwork.LocalPlayer.ActorNumber) && Delay < Time.time)
                        {
                            Delay = Time.time + 1;
                            GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", RpcTarget.All, VRRig.LocalRig.playerColor.r, VRRig.LocalRig.playerColor.g, VRRig.LocalRig.playerColor.b);
                        }
                    }
                    catch { }
                    GorillaComputer.instance.currentName = newName;

                    GorillaComputer.instance.SetLocalNameTagText(GorillaComputer.instance.currentName);
                    GorillaComputer.instance.savedName = GorillaComputer.instance.currentName;
                    PlayerPrefs.SetString("playerName", GorillaComputer.instance.currentName);
                    PlayerPrefs.Save();

                    PhotonNetwork.LocalPlayer.NickName = newName;
                }
            }
        }

        string newName;
        public override void OnPageUpdate()
        {
            string cooldownText = Time.time < Delay ? $"Please wait..." : "";

            MonkeComputerManager.SetText($"Type in the new name that you want. To apply it, press enter.\n\nCurrent name: {GorillaComputer.instance.currentName}\nNew name: {newName}\n\n{cooldownText}");
        }
    }
}
