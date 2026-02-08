using UnityEngine;

public class EnableMultiTouch : MonoBehaviour
{
    void Start()
    {
        Input.multiTouchEnabled = true;
        Debug.Log("Мультитач включён: " + Input.multiTouchEnabled);
    }
}