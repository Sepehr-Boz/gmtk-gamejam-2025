using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using MoreMountains.Feedbacks;
using UnityEngine;


public class HealthComponent : MonoBehaviour{
    public int health;
    public int maxHealth;


    [SerializeField] private MMF_Player _hitAnimation;

    public void Flash(){
        _hitAnimation.PlayFeedbacks();
    }
}