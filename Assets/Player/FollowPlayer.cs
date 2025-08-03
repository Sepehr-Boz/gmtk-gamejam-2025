using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class FollowPlayer : MonoBehaviour{
    public Transform target;

    void Update(){
        transform.position = target.position;
    }
}