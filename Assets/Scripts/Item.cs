using UnityEngine;

public class Item : MonoBehaviour
{
    #region Constants
    const float NOSE_DAMAGE = -20;
    const float ERROR_FORCE = 100;
    const float POSITIVE_HEAL = 20;
    #endregion
    #region Enums
    public enum ItemTypes
    {
        None,
        Nose,
        ErrorCode,
        PositiveWords,
    }
    #endregion
    #region Properties
    [field: SerializeField] public ItemTypes Type { get; set; }
    #endregion

    #region Fields
    #endregion

    #region Unity Callbacks
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Jetpack jetpack = collision.gameObject.GetComponent<Jetpack>();
            switch (Type)
            {
                case ItemTypes.Nose:
                    jetpack.AddEnergy(NOSE_DAMAGE);
                    break;
                case ItemTypes.ErrorCode:
                    if (jetpack.Flying)
                        jetpack.GetComponent<Rigidbody2D>().AddForce(Vector2.down * ERROR_FORCE);
                    else
                        jetpack.transform.Translate(Vector2.down * 2.5f);
                    break;
                case ItemTypes.PositiveWords:
                    jetpack.AddEnergy(POSITIVE_HEAL);
                    break;
               
            }
            Destroy(gameObject); 
        }
    }
    #endregion

    #region Public Methods
    #endregion

    #region Private Methods
    #endregion
}

