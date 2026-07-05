using UnityEngine;

public class NetworkTestInput : MonoBehaviour
{
    [SerializeField] private NetworkGameController networkGameController;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            Debug.Log("[NetworkTestInput] Test move e2 -> e4");

            networkGameController.TryMove(
                new BoardPosition(4, 1),
                new BoardPosition(4, 3)
            );
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            Debug.Log("[NetworkTestInput] Test move e7 -> e5");

            networkGameController.TryMove(
                new BoardPosition(4, 6),
                new BoardPosition(4, 4)
            );
        }

        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            Debug.Log("[NetworkTestInput] Submit battle Left");
            networkGameController.SubmitBattleChoice(BattleChoice.Left);
        }

        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            Debug.Log("[NetworkTestInput] Submit battle Right");
            networkGameController.SubmitBattleChoice(BattleChoice.Right);
        }
    }
}