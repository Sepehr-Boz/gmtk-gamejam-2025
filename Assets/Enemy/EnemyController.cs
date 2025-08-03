using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private int _contactDamage;


    [Space(10), Header("Components")]
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private HealthComponent _healthComponent;

    //--------------------------------------------------------------------------------------------------//

    void Update()
    {
        if (_healthComponent.health <= 0){
            gameObject.SetActive(false);
        }

        // find the player and move towards it
        Vector3 dir = 
            (CurrentPlayer.Player.transform.position - transform.position)
            .normalized;

        transform.forward = dir;
        
        dir *= _moveSpeed * Time.deltaTime;
        _rigidbody.MovePosition(transform.position + dir);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Player")){
            if (collision.gameObject.GetComponent<PlayerController>().isAttacking) return;
            collision.gameObject.GetComponent<HealthComponent>().health -= _contactDamage;
            collision.gameObject.GetComponent<HealthComponent>().Flash();
        }
    }

}
