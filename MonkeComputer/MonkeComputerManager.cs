using System.Collections.Generic;
using BepInEx;
using GorillaNetworking;
using HarmonyLib;
using MonkeComputer.Pages;

namespace MonkeComputer
{
    [BepInPlugin(PluginInfo.Identifier, PluginInfo.Title, PluginInfo.Version)]
    public class MonkeComputerManager : BaseUnityPlugin
    {
        static List<MonkePage> Pages = new List<MonkePage>();

        void Awake()
        {
            DontDestroyOnLoad(this);
            new Harmony(PluginInfo.Identifier).PatchAll();

            RegisterPage(new Welcome());

            RegisterPage(new Room());
            RegisterPage(new Name_());
            RegisterPage(new Color_());

            RegisterPage(new Turn());
            RegisterPage(new Mic());

            RegisterPage(new Queue());
            RegisterPage(new Group());
            
            RegisterPage(new Info());
            //RegisterPage(new Example());

            Pages[0].OnPageSet();
        }

        public static void Update()
        {
            Pages[CurrentPage].OnPageUpdate();

            FunctionText = "";
            for (int i = 1; Pages.Count > i; i++)
            {
                MonkePage page = Pages[i];

                string formattedName = page.Name.Length > 6 ? page.Name.Substring(0, 5) + "." : page.Name;

                FunctionText += CurrentPage != i ? $"<color=grey>[<color=white>{formattedName}</color>]</color>" : $"[<color=white>{formattedName}</color>]";
                FunctionText += "\n";
            }
            GorillaComputer.instance.functionSelectText.Set(FunctionText);
        }

        static int CurrentPage = 0;

        public static void KeyPress(GorillaKeyboardBindings key)
        {
            if (CurrentPage == 0)
            {
                CurrentPage = 1;
                Pages[CurrentPage].OnPageSet();
                return;
            }

            if (key == GorillaKeyboardBindings.up)
            {
                CurrentPage--;
                if (CurrentPage <= 0) CurrentPage = Pages.Count - 1;
                Pages[CurrentPage].OnPageSet();
            }
            else if (key == GorillaKeyboardBindings.down)
            {
                CurrentPage++;
                if (CurrentPage >= Pages.Count) CurrentPage = 1;
                Pages[CurrentPage].OnPageSet();
            }
            else
            {
                string formatted = key.ToString().Replace("one", "1").Replace("two", "2").Replace("three", "3").Replace("four", "4").Replace("five", "5").Replace("six", "6").Replace("seven", "7").Replace("eight", "8").Replace("nine", "9").Replace("zero", "0");

                Pages[CurrentPage].KeyPressed(formatted);
            }
        }

        public static string FunctionText;
        public static string ScreenText;

        static GorillaKeyboardBindings[] functions = new GorillaKeyboardBindings[]
        {
            GorillaKeyboardBindings.up,
            GorillaKeyboardBindings.down,
            GorillaKeyboardBindings.delete,
            GorillaKeyboardBindings.enter,
            GorillaKeyboardBindings.option1,
            GorillaKeyboardBindings.option2,
            GorillaKeyboardBindings.option3,
            GorillaKeyboardBindings.option4,
            GorillaKeyboardBindings.none,
            GorillaKeyboardBindings.messages
        };

        public static bool IsFunction(string button)
        {
            foreach (GorillaKeyboardBindings binding  in functions)
            {
                if (binding.ToString() == button) return true;
            }
            return false;
        }

        public static void RegisterPage(MonkePage page) => Pages.Add(page);
        public static void SetText(string text) => ScreenText = text;
    }
}
