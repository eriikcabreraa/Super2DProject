using System.Collections.Generic;
using UnityEngine;

public class ItemSpawner : MonoBehaviour
{
    #region Properties
    #endregion

    #region Fields
    [SerializeField] private float _minSpawnTime = 1f;
    [SerializeField] private float _maxSpawnTime = 5f;
    private float _nextSpawnTime = 5f;
    [SerializeField] private List<Item> _spawnList;

    private float _cronoTime = 0f;
    #endregion

    #region Unity Callbacks
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
         ResetTime();
    }

    // Update is called once per frame
    void Update()
    {
        _cronoTime += Time.deltaTime;
        if (_cronoTime > _nextSpawnTime)
        {
            SpawnItem();
            ResetTime();
            
        }

    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    private void ResetTime()
    {
        _cronoTime = 0f;
        _nextSpawnTime = Random.Range(_minSpawnTime, _maxSpawnTime);
    }

    private void SpawnItem()
    {
        //Random object from the list
        int index = Random.Range(0, _spawnList.Count);

        //Random horizontal position 
        float xPos = Random.Range(-7f, 7f);
        Vector2 itemPosition = new Vector2(xPos, transform.position.y);
        
        //Instantiate the object
        Item newItem = Instantiate(_spawnList[index], itemPosition, Quaternion.identity);

        //Add random torque to the object
        float torqueForce = Random.Range(-70f, 70f);
        newItem.GetComponent<Rigidbody2D>().AddTorque(torqueForce);

        //Dificulty increase over time
        if (_maxSpawnTime > _minSpawnTime)
        {
            _maxSpawnTime -= 0.1f;
        }
    }
    #endregion
}

