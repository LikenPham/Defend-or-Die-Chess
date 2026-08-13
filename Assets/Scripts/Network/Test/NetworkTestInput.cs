using UnityEngine;
using UnityEngine.InputSystem;

public sealed class NetworkTestInput : MonoBehaviour
{
    [SerializeField]
    private NetworkGameController networkGameController;

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null ||
            networkGameController == null)
        {
            return;
        }

        // White: e2 -> e4
        if (keyboard.digit1Key.wasPressedThisFrame)
        {
            Debug.Log(
                "[NetworkTestInput] Test White e2 -> e4"
            );

            networkGameController.TryMove(
                new BoardPosition(4, 1),
                new BoardPosition(4, 3)
            );
        }

        // Black: d7 -> d5
        if (keyboard.digit2Key.wasPressedThisFrame)
        {
            Debug.Log(
                "[NetworkTestInput] Test Black d7 -> d5"
            );

            networkGameController.TryMove(
                new BoardPosition(3, 6),
                new BoardPosition(3, 4)
            );
        }

        // White captures: e4 -> d5
        if (keyboard.digit3Key.wasPressedThisFrame)
        {
            Debug.Log(
                "[NetworkTestInput] Test capture e4 -> d5"
            );

            networkGameController.TryMove(
                new BoardPosition(4, 3),
                new BoardPosition(3, 4)
            );
        }

        if (keyboard.leftArrowKey.wasPressedThisFrame)
        {
            networkGameController.SubmitBattleChoice(
                BattleChoice.Left
            );
        }

        if (keyboard.rightArrowKey.wasPressedThisFrame)
        {
            networkGameController.SubmitBattleChoice(
                BattleChoice.Right
            );
        }
    }
}