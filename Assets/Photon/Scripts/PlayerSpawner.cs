using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Fusion;

public class PlayerSpawner : SimulationBehaviour, IPlayerJoined
{
    [SerializeField] private GameObject _playerPrefab;

    public void PlayerJoined(PlayerRef player)
    {
        // Esto no sirve más: Instantiate(_playerPrefab);
        if (player == Runner.LocalPlayer)
        {
            Runner.Spawn(_playerPrefab, Vector3.zero, Quaternion.identity);
        }
    }
}
