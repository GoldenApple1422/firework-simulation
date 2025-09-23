using DrawingLib.Input;
using Microsoft.Xna.Framework.Input;
public class CustomKeyboard : ICustomKeyboard
{

    public static CustomKeyboard Instance { get; } = new();
    public KeyboardState Previous { get; set; }
    public KeyboardState Current { get; set; }


    private CustomKeyboard()
    {
        Previous = Keyboard.GetState();
        Current = Keyboard.GetState();
    }
    public bool IsKeyClicked(Keys key)
    {
        return Current.IsKeyUp(key) && Previous.IsKeyDown(key);
    }
    public bool IsKeyDown(Keys key)
    {
        return Current.IsKeyDown(key);
    }
    public void Update()
    {
        Previous = Current;
        Current = Keyboard.GetState();
    }
}