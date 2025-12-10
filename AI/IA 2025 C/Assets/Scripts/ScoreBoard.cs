using System.Collections.Generic;
using UnityEngine;

public class PlayerStats
{
    public int TotalDowns;
    public int TotalDeaths;
}

public class ScoreBoard : MonoBehaviour
{

    public Dictionary<PlayerInterface, PlayerStats> _PlayerStats = new Dictionary<PlayerInterface, PlayerStats>();
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player[] players = FindObjectsByType<Player>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (var player in players)
        {
            _PlayerStats.Add(player.GetComponent<PlayerInterface>(), new PlayerStats());
        }

        PlayerInterface.playerDownedEvent += OnPlayerDowned;
        PlayerInterface.playerDiedEvent += OnPlayerDied;
    }

    private void OnPlayerDowned(PlayerInterface player)
    {
        //subimos el numero de downs uno
        _PlayerStats[player].TotalDowns++;
        Debug.Log($"numero de downs de {player.gameObject.name} es de {_PlayerStats[player].TotalDowns}");
    }
    
    private void OnPlayerDied(PlayerInterface player)
    {
        //subimos el numero de downs uno
        
        Debug.Log($"numero de deaths de {player.gameObject.name} es de {_PlayerStats[player].TotalDeaths}");
    }

    private void OnDisable()
    {
        PlayerInterface.playerDownedEvent -= OnPlayerDowned;
        PlayerInterface.playerDiedEvent -= OnPlayerDied;
    }
    
    // Update is called once per frame
    void Update()
    {
        
    }
}
