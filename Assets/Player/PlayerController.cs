using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using DG.Tweening;
using MoreMountains.Feedbacks;

public class PlayerController : MonoBehaviour
{
    [Header("Stats")]
    [SerializeField] private float _moveSpeed;
    [SerializeField] private float _sprintSpeed;
    [SerializeField] private float _jumpSpeed;
    [SerializeField] private float _basicAttackCooldown;
    [SerializeField] private float _specialAttackCooldown;
    [SerializeField] private int _attackDamage;
    

    [Space(10), SerializeField] private GameObject _phantomPrefab;

    [Space(10), SerializeField] private Vector3 _spawnPosition = Vector3.zero;

    private bool _isJumping = false;
    public bool isAttacking = false;
    private bool _canBasicAttack = true;
    private bool _canSpecialAttack = true;


    [Space(10), Header("Animations")]
    [SerializeField] private MMF_Player _moveAnimation;
    [SerializeField] private MMF_Player _basicAttackAnimation;
    [SerializeField] private MMF_Player _specialAttackAnimation;


    [Space(10), Header("Components")]
    [SerializeField] private Rigidbody _rigidbody;
    [SerializeField] private HealthComponent _healthComponent;

    //--------------------------------------------------------------------------------------------------//
    // cooldowns

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground")){
            _isJumping = false;
        }
        else if (collision.gameObject.CompareTag("Enemy")){
            collision.gameObject.GetComponent<HealthComponent>().health -= _attackDamage;
            collision.gameObject.GetComponent<HealthComponent>().Flash();
        }
    }

    private IEnumerator BasicAttackCooldown(){
        _canBasicAttack = false;
        yield return new WaitForSeconds(_basicAttackCooldown);
        _canBasicAttack = true;
    }

    private IEnumerator SpecialAttackCooldown(){
        _canSpecialAttack = false;
        yield return new WaitForSeconds(_specialAttackCooldown);
        _canSpecialAttack = true;
    }

    //--------------------------------------------------------------------------------------------------//

    public void Move(Vector3 dir, bool isSprinting = false){
        if (_isJumping && dir.y > 0){
            dir.y = 0;
        }
        dir.Normalize();
        dir.x *= isSprinting ? _sprintSpeed : _moveSpeed;
        dir.z *= isSprinting ? _sprintSpeed : _moveSpeed;
        dir.y *= _jumpSpeed;
        dir *= Time.deltaTime;
        if (dir.y > 0){
            _isJumping = true;
        }

        if (dir.x != 0 || dir.z != 0){
            _moveAnimation.PlayFeedbacks();
        }
        _rigidbody.MovePosition(transform.position + dir);
    }

    public void RotateTo(Vector3 moveDir){
        transform.LookAt(worldPosition: transform.position + moveDir);
    }


    public void BasicAttack(){
        if (!_canBasicAttack) return;

        _basicAttackAnimation.PlayFeedbacks();
        StartCoroutine(BasicAttackCooldown());
    }

    public void SpecialAttack(){
        if (!_canSpecialAttack) return;

        _specialAttackAnimation.PlayFeedbacks();
        StartCoroutine(SpecialAttackCooldown());
    }

    public GameObject SpawnNewPhantom(IEnumerable<PlayerAction> phantomActions){
        GameObject newPhantom = Instantiate(
            original: _phantomPrefab, position: _spawnPosition,
            rotation: Quaternion.identity);
        PlayerPhantom newPhantomController = newPhantom.GetComponent<PlayerPhantom>();

        newPhantomController.SetActions(phantomActions);
        newPhantomController.Begin();

        return newPhantom;
    }
    public void ResetPlayer(){
        _rigidbody.linearVelocity = Vector3.zero;
        _rigidbody.angularVelocity = Vector3.zero;
        transform.position = _spawnPosition;
    }

    //--------------------------------------------------------------------------------------------------//
    // unity methods

    void OnEnable(){
        transform.position = _spawnPosition;
    }

    void Update()
    {
        if (_healthComponent.health <= 0){
            gameObject.SetActive(false);
        }
    }

}
