using System;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class Jetpack : MonoBehaviour
{
    public enum Direction
    {
        Left,
        Right
    }
    #region Properties
    public float Energy { get; set; }
    public bool Flying { get; set; }
    #endregion

    #region Fields
    private Rigidbody2D _target;
    [SerializeField] private float _maxEnergy;
    [SerializeField] private float _energyFlyingRatio;
    [SerializeField] private float _energyRegenerationRatio;
    [SerializeField] private float _horizontalForce;
    [SerializeField] private float _flyForce;


    #endregion

    #region Unity Callbacks

    void Awake()
    {
        _target = GetComponent<Rigidbody2D>();
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Energy = _maxEnergy;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (Flying)
        {
            DoFly();
        }
    }

    #endregion

    #region Public Methods
    public void FlyUp()
    {
        Flying = true;
    }

    public void StopFlying()
    {
        Flying = false;
    }

    public void Regenerate()
    {
        Energy += _energyRegenerationRatio;
    }
    public void Regenerate(float energy)
    {
        Energy += energy;
    }

    public void FlyHorizontal(Direction flyDirection)
    {
        if (!Flying)
        {
            return;
        }
        if (flyDirection == Direction.Left)
        {
            _target.AddForce(Vector2.left * _horizontalForce);
        }
        else
        {
            _target.AddForce(Vector2.right * _horizontalForce);
        }
    }
    #endregion

    #region Private Methods
    private void DoFly()
    {
        if (Energy > 0)
        {
            _target.AddForce(Vector2.up * _flyForce);
            Energy -= _energyFlyingRatio;
        }
        else
        {
            Flying = false;
        }

    }
    #endregion
}

