using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckGround : MonoBehaviour
{
    public static bool isOnGround;

    private void OnTriggerEnter2D(Collider2D collision) {
        isOnGround = true;
    }


}
