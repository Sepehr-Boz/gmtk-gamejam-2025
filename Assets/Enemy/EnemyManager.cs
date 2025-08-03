using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using TMPro;


public class EnemyManager : MonoBehaviour{
    public static EnemyManager Instance;

    private List<GameObject> _allEnemies = new();

    [SerializeField] private float _initialDelayBeforeStart = 5f;
    [SerializeField] private float _waveTime = 3f;
    [SerializeField] private int _increasedNumSpawnsWaveInterval = 3;
    [SerializeField] private int _increasedHPWaveInterval = 5;
    [SerializeField] private List<Transform> _spawnPositions = new();
    [SerializeField] private GameObject _enemyPrefab;

    [Space(10), SerializeField] private TextMeshProUGUI _waveNumTMP;

    private int _waveNum = 0;
    private System.Random _random;

    //--------------------------------------------------------------------------------------------------//
    // unity methods

    void Start()
    {
        _random = new();
        StartCoroutine(SpawnWaves());
    }

    void Update()
    {
        if (!CurrentPlayer.Player.gameObject.activeSelf){
            StopCoroutine(SpawnWaves());
            foreach (GameObject enemy in _allEnemies) Destroy(enemy);
        }
    }


    //--------------------------------------------------------------------------------------------------//

    private IEnumerator SpawnWaves(){
        WaitForSeconds waveWait = new WaitForSeconds(_waveTime);

        _waveNum = 0;
        yield return new WaitForSeconds(_initialDelayBeforeStart);

        while (true){
            // spawn a new wave
            _waveNum++;
            _waveNumTMP.text = $"Wave : {_waveNum}";
            SpawnWave();
            yield return waveWait;
        }
    }

    private void SpawnWave(){
        // spawn 1 extra enemy every 3 waves
        // increase the enemy hp by 1 every 5 waves
        // spawn each enemy at a random position
        // do wavenum / 3 + 1 so that the minimum is always 1 and increases from there
        int spawnHP = 10 + (_waveNum / _increasedHPWaveInterval);
        for (int i = 0; i < (_waveNum / _increasedNumSpawnsWaveInterval) + 1; i++){
            GameObject newEnemy = GetValidEnemy();
            newEnemy.GetComponent<HealthComponent>().health = spawnHP;
            newEnemy.transform.position = _spawnPositions[_random.Next(0, _spawnPositions.Count)].position;
            newEnemy.SetActive(true);
        }
    }

    private GameObject GetValidEnemy(){
        // returns either an inactive(killed) enemy or instantiates a new one if one doesnt exist
        foreach (GameObject enemy in _allEnemies){
            if (enemy.activeSelf) continue;
            return enemy;
        }

        _enemyPrefab.SetActive(false);
        GameObject newEnemy = Instantiate(_enemyPrefab);
        _allEnemies.Add(newEnemy);
        _enemyPrefab.SetActive(true);
        return newEnemy;
    }
}