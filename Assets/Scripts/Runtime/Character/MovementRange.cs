using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovementRange : MonoBehaviour
{
    private void Awake()
    {
        GetComponent<SpriteRenderer>().enabled =false;
    }
}
