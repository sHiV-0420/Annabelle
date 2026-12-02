using UnityEngine;

public class PlayerMode : MonoBehaviour
{
    public static PlayerMode instance;

    public bool canMelee = false;
    public bool canShoot = false;

    void Awake()
    {
        instance = this;
    }

    public void SetLevel(int level)
    {
        if (level == 1)
        {
            canMelee = false;
            canShoot = false;
        }
        else if (level == 2)
        {
            canMelee = true;
            canShoot = false;
        }
        else if (level == 3)
        {
            canMelee = true;
            canShoot = true;
        }
    }
}