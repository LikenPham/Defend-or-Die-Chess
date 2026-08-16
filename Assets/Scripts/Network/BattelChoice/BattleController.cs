using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleController : MonoBehaviour
{
    [SerializeField]
    private BattleVisualController visualController;

    [Header("Buttons")]
    [SerializeField] private Button leftButton;
    [SerializeField] private Button rightButton;

    [Header("UI")]
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private TMP_Text roleText;

    private BattleChoice attackerChoice = BattleChoice.None;
    private BattleChoice defenderChoice = BattleChoice.None;

    private BattleRole playerRole;

    private PieceData attackerPiece;
    private PieceData defenderPiece;

    public event Action<BattleResult> OnBattleResolved;

    private void Start()
    {
        ResetBattle();

        OnBattleResolved += OnBattleResult;
    }

    public void ChooseLeft()
    {
        Choose(BattleChoice.Left);
    }

    public void ChooseRight()
    {
        Choose(BattleChoice.Right);
    }

    private void Choose(BattleChoice choice)
    {
        if (playerRole == BattleRole.Attacker)
        {
            if (attackerChoice != BattleChoice.None)
                return;

            attackerChoice = choice;
            defenderChoice = GetRandomChoice();
        }
        else if (playerRole == BattleRole.Defender)
        {
            if (defenderChoice != BattleChoice.None)
                return;

            defenderChoice = choice;
            attackerChoice = GetRandomChoice();
        }
        else
        {
            return;
        }

        TryResolveBattle();
    }

    public void SetAttackerChoice(BattleChoice choice)
    {
        if (attackerChoice != BattleChoice.None)
            return;

        attackerChoice = choice;
    }

    public void SetDefenderChoice(BattleChoice choice)
    {
        if (defenderChoice != BattleChoice.None)
            return;

        defenderChoice = choice;
    }

    private void TryResolveBattle()
    {
        if (attackerChoice == BattleChoice.None ||
            defenderChoice == BattleChoice.None)
        {
            return;
        }

        BattleResult result = BattleResolver.Resolve(
            attackerChoice,
            defenderChoice
        );

        visualController.ShowBattleChoices(
        attackerChoice,
        defenderChoice
    );

        ShowResult(result);

        OnBattleResolved?.Invoke(result);
    }

    private void ShowResult(BattleResult result)
    {
        switch (result)
        {
            case BattleResult.Hit:
                resultText.text = "HIT!";
                break;

            case BattleResult.Block:
                resultText.text = "BLOCK!";
                break;

            default:
                resultText.text = "";
                break;
        }
    }

    public void ResetBattle()
    {
        attackerChoice = BattleChoice.None;
        defenderChoice = BattleChoice.None;

        leftButton.interactable = false;
        rightButton.interactable = false;

        resultText.text = "";
    }

    public void StartBattle(BattleRole role, PieceData attacker, PieceData defender)
    {
        playerRole = role;
        attackerPiece = attacker;
        defenderPiece = defender;

        if (playerRole == BattleRole.Attacker)
        {
            roleText.text = "ATTACK";
        }
        else if (playerRole == BattleRole.Defender)
        {
            roleText.text = "DEFEND";
        }

        leftButton.interactable = true;
        rightButton.interactable = true;

        Debug.Log(
        $"Battle Start: " +
        $"{attackerPiece.Color} {attackerPiece.Type} " +
        $"vs " +
        $"{defenderPiece.Color} {defenderPiece.Type}"
    );

        visualController.SetupBattle(
        attackerPiece,
        defenderPiece,
        playerRole
    );
    }

    private BattleChoice GetRandomChoice()
    {
        return UnityEngine.Random.Range(0, 2) == 0
            ? BattleChoice.Left
            : BattleChoice.Right;
    }

    public void TestAttack()
    {
        PieceData attacker = new PieceData
        {
            Id = 1,
            Type = PieceType.Pawn,
            Color = PieceColor.White,
            IsAlive = true
        };

        PieceData defender = new PieceData
        {
            Id = 2,
            Type = PieceType.Knight,
            Color = PieceColor.Black,
            IsAlive = true
        };

        StartBattle(
            BattleRole.Attacker,
            attacker,
            defender
        );
    }

    public void TestDefend()
    {
        PieceData attacker = new PieceData
        {
            Id = 1,
            Type = PieceType.Pawn,
            Color = PieceColor.White,
            IsAlive = true
        };

        PieceData defender = new PieceData
        {
            Id = 2,
            Type = PieceType.Knight,
            Color = PieceColor.Black,
            IsAlive = true
        };

        StartBattle(
            BattleRole.Defender,
            attacker,
            defender
        );
    }

    private void OnBattleResult(BattleResult result)
    {
        Debug.Log($"Battle Result: {result}");
    }
}