using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputReader : MonoBehaviour
{
    public Vector2 MoveInput { get; private set; }
    public bool IsRunning { get; private set; }
    public bool JumpPressedThisFrame { get; private set; }
    public bool DodgePressedThisFrame { get; private set; }

    void Update()
    {
        if (Keyboard.current == null)
        {
            DodgePressedThisFrame = false;
            MoveInput = Vector2.zero;
            IsRunning = false;
            JumpPressedThisFrame = false;
            return;
        }

        float x = 0f;
        float y = 0f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.sKey.isPressed) y -= 1f;
        if (Keyboard.current.wKey.isPressed) y += 1f;

        MoveInput = Vector2.ClampMagnitude(new Vector2(x, y), 1f);
        IsRunning = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
        JumpPressedThisFrame = Keyboard.current.spaceKey.wasPressedThisFrame;
        DodgePressedThisFrame = Keyboard.current.leftCtrlKey.wasPressedThisFrame;
    }
}