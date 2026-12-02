
using System.IO;
using System.Reflection;
using HarmonyLib;
using TMPro;
using UnityEngine;

namespace MonkeComputer.Patches
{
    [HarmonyPatch(typeof(GorillaComputerTerminal), "OnEnable")]
    class InterfacePatch
    {
        static void Prefix(GorillaComputerTerminal __instance)
        {
            if (__instance.gameObject.GetComponent<Behaviour>() == null)
            {
                __instance.gameObject.AddComponent<Behaviour>().terminal = __instance;
            }
        }

        class Behaviour : MonoBehaviour
        {
            public GorillaComputerTerminal terminal;
            public GameObject computer;

            static AssetBundle bundle;

            TextMeshPro Functions;
            TextMeshPro Data;

            void Start()
            {
                if (bundle == null) bundle = LoadBundle("MonkeComputer/instelscomputer");
                GameObject prefab = bundle.LoadAsset<GameObject>("Computer");

                computer = Instantiate(prefab, terminal.monitorMesh.transform);
                computer.transform.localScale = Vector3.one * 0.055f;
                computer.transform.position = terminal.monitorMesh.transform.position;
                computer.transform.rotation = terminal.monitorMesh.transform.rotation;
                computer.transform.Rotate(180, 90, 0);
                computer.transform.position += computer.transform.right * -0.53f;
                computer.transform.position += computer.transform.up * 0.33f;

                Data = computer.transform.Find("Monitor").Find("Data").GetComponent<TextMeshPro>();
                Functions = computer.transform.Find("Monitor").Find("Functions").GetComponent<TextMeshPro>();
            }

            void Update()
            {
                Data.text = MonkeComputerManager.ScreenText;
                Functions.text = MonkeComputerManager.FunctionText;
            }

            AssetBundle LoadBundle(string path)
            {
                string RealPath = path.Replace("/", ".");
                Stream stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(RealPath);
                using (stream)
                {
                    return AssetBundle.LoadFromStream(stream);
                }
            }
        }
    }
}
