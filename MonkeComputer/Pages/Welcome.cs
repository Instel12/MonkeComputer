namespace MonkeComputer.Pages
{
    public class Welcome : MonkePage
    {
        public override string Name => "Welcome";

        public override void OnPageUpdate()
        {
            MonkeComputerManager.SetText($"Monke Computer\n\nPlayers online: {HowManyMonke.ThisMany}\n\nPress any key to begin.");
        }
    }
}
