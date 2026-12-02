# MonkeComputer

Monke Computer is a mod for Gorilla Tag that replaces the in game computer terminal with a custom one capible of more.

<img src="Screenshots/Preview.png">


<details>
<summary>For Developers</summary>
This is an example class for creating a page.

```cs
namespace MonkeComputer.Pages
{
    public class Example : MonkePage
    {
        // Set this to whatever you want your page to show up as on the side.
        public override string Name => "Example";

        public override void OnPageSet()
        {
            // This is called when the user switches over to this page.

            MonkeComputerManager.SetText("Page loaded!");
        }

        public override void OnPageUpdate()
        {
            // This function is called every frame while the game is on the page.
        }

        public override void KeyPressed(string Key)
        {
            // This function is called every time a key is pressed.

            // This is every key string:
            // 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, up, down, delete, enter, option1, option2, option3, A, B, C, D, E, F, G, H, I, J, K, L, M, N, O, P, Q, R, S, T, U, V, W, X, Y, Z, option4, none, messages

            // This will show whenever a key is pressed
            MonkeComputerManager.SetText($"Key pressed: {Key}");
        }
    }
}
```

At any time, but preferably at the beginning, you can register this page like this:
```cs
MonkeComputerManager.RegisterPage(new Example());
```
</details>

> I nor MonkeComputer are in any way affiliated or endorsed by Another Axiom or Gorilla Tag.