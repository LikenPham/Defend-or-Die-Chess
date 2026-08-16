using UnityEngine;

public class BattleVisualController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BattlePieceProvider pieceProvider;

    [Header("Spawn Points")]
    [SerializeField] private Transform attackerSpawnPoint;
    [SerializeField] private Transform defenderSpawnPoint;

    [Header("Player Camera")]
    [SerializeField] private Transform attackerCameraPoint;
    [SerializeField] private Transform defenderCameraPoint;
    [SerializeField] private Camera battleCamera;

    [Header("Weapon / Shield")]
    [SerializeField] private GameObject spearPrefab;
    [SerializeField] private GameObject shieldPrefab;

    [Header("Weapon Spawn Points")]
    [SerializeField] private Transform attackerLeftPoint;
    [SerializeField] private Transform attackerRightPoint;

    [Header("Shield Spawn Points")]
    [SerializeField] private Transform defenderLeftPoint;
    [SerializeField] private Transform defenderRightPoint;

    private GameObject attackerObject;
    private GameObject defenderObject;

    private GameObject spearObject;
    private GameObject shieldObject;

    public void SetupBattle(
        PieceData attacker,
        PieceData defender,
        BattleRole playerRole)
    {
        ClearBattle();

        GameObject attackerPrefab =
            pieceProvider.GetPrefab(attacker);

        GameObject defenderPrefab =
            pieceProvider.GetPrefab(defender);

        if (attackerPrefab == null)
        {
            Debug.LogError(
                $"Battle: Attacker prefab is NULL. " +
                $"{attacker.Color} {attacker.Type}"
            );

            return;
        }

        if (defenderPrefab == null)
        {
            Debug.LogError(
                $"Battle: Defender prefab is NULL. " +
                $"{defender.Color} {defender.Type}"
            );

            return;
        }

        Debug.Log(
        $"Attacker prefab: {attackerPrefab.name}"
    );

        Debug.Log(
            $"Defender prefab: {defenderPrefab.name}"
        );

        attackerObject = Instantiate(
            attackerPrefab,
            attackerSpawnPoint.position,
            attackerSpawnPoint.rotation
        );

        defenderObject = Instantiate(
            defenderPrefab,
            defenderSpawnPoint.position,
            defenderSpawnPoint.rotation
        );

        Debug.Log(
        $"Spawned attacker at {attackerSpawnPoint.position}"
    );

        Debug.Log(
            $"Spawned defender at {defenderSpawnPoint.position}"
        );

        SetupCamera(playerRole);

        Debug.Log(
        $"Battle Visual: " +
        $"{attacker.Color} {attacker.Type} vs " +
        $"{defender.Color} {defender.Type}"
    );
    }

    private void SetupCamera(BattleRole playerRole)
    {
        Transform cameraPoint;

        if (playerRole == BattleRole.Attacker)
        {
            cameraPoint = attackerCameraPoint;
        }
        else
        {
            cameraPoint = defenderCameraPoint;
        }

        battleCamera.transform.SetPositionAndRotation(
            cameraPoint.position,
            cameraPoint.rotation
        );
    }

    public void ShowAttack(BattleChoice choice)
    {
        Transform spawnPoint = choice == BattleChoice.Left
        ? attackerLeftPoint
        : attackerRightPoint;

        spearObject = Instantiate(
            spearPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );
    }

    public void ShowDefense(BattleChoice choice)
    {
        Transform spawnPoint = choice == BattleChoice.Left
        ? defenderLeftPoint
        : defenderRightPoint;

        shieldObject = Instantiate(
            shieldPrefab,
            spawnPoint.position,
            spawnPoint.rotation * Quaternion.Euler(90f, 0f, 0f)
        );
    }

    public void ShowBattleChoices(
    BattleChoice attackerChoice,
    BattleChoice defenderChoice)
    {
        ClearWeapons();

        ShowAttack(attackerChoice);
        ShowDefense(defenderChoice);
    }

    private void ClearWeapons()
    {
        if (spearObject != null)
            Destroy(spearObject);

        if (shieldObject != null)
            Destroy(shieldObject);

        spearObject = null;
        shieldObject = null;
    }

    public void ClearBattle()
    {
        if (attackerObject != null)
            Destroy(attackerObject);

        if (defenderObject != null)
            Destroy(defenderObject);

        ClearWeapons();

        attackerObject = null;
        defenderObject = null;
    }
}