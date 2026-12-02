
using System;
using GorillaNetworking;
using Photon.Pun;
using UnityEngine;

namespace MonkeComputer.Pages
{
    public class Color_ : MonkePage
    {
        public override string Name => "Color";

        int SelectedColor = 0;

        public override void OnPageUpdate()
        {
            Color color = VRRig.LocalRig.playerColor;

            MonkeComputerManager.SetText($"Press option 1-3 to select the color you are changing. Press 0-9 to set the color's value.\n\n<color=red>Red</color>: {Math.Round(color.r * 9)}\n<color=green>Green</color>: {Math.Round(color.g * 9)}\n<color=blue>Blue</color>: {Math.Round(color.b * 9)}");
        }

        public override void KeyPressed(string Key)
        {
            if (Key == "option1")
            {
                SelectedColor = 0;
                return;
            }

            if (Key == "option2")
            {
                SelectedColor = 1;
                return;
            }

            if (Key == "option3")
            {
                SelectedColor = 2;
                return;
            }

            try
            {
                int color = int.Parse(Key);
                Color newColor = VRRig.LocalRig.playerColor;

                float value = color / 9f;

                if (SelectedColor == 0) newColor.r = value;
                if (SelectedColor == 1) newColor.g = value;
                if (SelectedColor == 2) newColor.b = value;

                GorillaTagger.Instance.UpdateColor(newColor.r, newColor.g, newColor.b);

                if (NetworkSystem.Instance.InRoom) GorillaTagger.Instance.myVRRig.SendRPC("RPC_InitializeNoobMaterial", RpcTarget.All, newColor.r, newColor.g, newColor.b);

                PlayerPrefs.SetFloat("redValue", newColor.r);
                PlayerPrefs.SetFloat("greenValue", newColor.g);
                PlayerPrefs.SetFloat("blueValue", newColor.b);

                PlayerPrefs.Save();
            }
            catch { }
        }
    }
}
