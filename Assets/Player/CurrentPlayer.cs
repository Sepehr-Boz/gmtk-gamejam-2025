using System;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;


public struct PlayerAction{
    public Action<PlayerController> action;
    public float timeBeforeAction;

    public PlayerAction(Action<PlayerController> action, float time){
        this.action = action;
        this.timeBeforeAction = time;
    }
}



[RequireComponent(typeof(PlayerController))]
public class CurrentPlayer : MonoBehaviour{
    [Header("Inputs")]
    [SerializeField] private KeyCode _forwardKeyCode = KeyCode.W; // wasd + mouse
    [SerializeField] private KeyCode _backwardKeyCode = KeyCode.S;
    [SerializeField] private KeyCode _leftKeyCode = KeyCode.A;
    [SerializeField] private KeyCode _rightKeyCode = KeyCode.D;
    [SerializeField] private KeyCode _jumpKeyCode = KeyCode.Space;
    [SerializeField] private KeyCode _sprintKeyCode = KeyCode.LeftShift;
    [SerializeField] private KeyCode _basicAttackKeyCode = KeyCode.Mouse0; // left + right mouse clicks
    [SerializeField] private KeyCode _specialAttackKeyCode = KeyCode.Mouse1;
    [SerializeField] private KeyCode _respawnKeyCode = KeyCode.Q; // q

    [Space(10), SerializeField] private PlayerController _controller;

    [Space(10), SerializeField] private TextMeshProUGUI _healthTMP;
    [SerializeField] private Material _healthMat;
    [Space(10), SerializeField] private GameObject _gameMenu;
    [SerializeField] private GameObject _endMenu;

    private Queue<PlayerAction> _actionsPerformed = new();
    private List<GameObject> _phantomsSpawned = new();

    public static CurrentPlayer Player;

    //--------------------------------------------------------------------------------------------------//

    void Awake()
    {
        if (Player != null && Player != this) Destroy(gameObject);
        else Player = this;
    }

    void Start(){
        _controller.ResetPlayer();
    }

    void Update(){
        // update ui based on health
        HealthComponent healthComponent = GetComponent<HealthComponent>();
        _healthTMP.text = $"HP : {healthComponent.health} / {healthComponent.maxHealth}";
        _healthMat.SetFloat("_CurrentValue", healthComponent.health);
        _healthMat.SetFloat("_MaxValue", healthComponent.maxHealth);

        // if died then destroy self and all phantoms
        if (healthComponent.health <= 0){
            _gameMenu.SetActive(false);
            _endMenu.SetActive(true);

            foreach (GameObject phantom in _phantomsSpawned){
                Destroy(phantom);
            }
            gameObject.SetActive(false); // set inactive rather than destroying self to prevent errors from FollowPlayer.cs
        }


        // check respawn
        if (Input.GetKeyDown(_respawnKeyCode)){
            Respawn();
        }


        // check movement
        Vector3 moveDir = CalculateMoveDirection();
        bool sprintKeyPressed = Input.GetKey(_sprintKeyCode);
        _controller.Move(moveDir, sprintKeyPressed);
        _actionsPerformed.Enqueue(new PlayerAction(
            action: p => p.Move(moveDir, sprintKeyPressed),
            time: Time.deltaTime
        ));


        // rotate based on movedir
        _controller.RotateTo(moveDir);


        // check attack presses
        if (Input.GetKeyDown(_basicAttackKeyCode)){
            _controller.BasicAttack();
            _actionsPerformed.Enqueue(new PlayerAction(
                action: p => p.BasicAttack(),
                time: 0
            ));
        }


        if (Input.GetKeyDown(_specialAttackKeyCode)){
            _controller.SpecialAttack();
            _actionsPerformed.Enqueue(new PlayerAction(
                action: p => p.SpecialAttack(),
                time: 0
            ));
        }
    }



    //--------------------------------------------------------------------------------------------------//        

    public void Respawn(){
        // when respawing, reset the rigidbody and position
        _controller.ResetPlayer();

        // spawn a new phantom and add to the ones spawned
        _phantomsSpawned.Add(_controller.SpawnNewPhantom(_actionsPerformed));
        _actionsPerformed.Clear();
    }

    private Vector3 CalculateMoveDirection(){
        Vector3 dir = Vector3.zero;
        // left/right affect x
        // forward/backward affect z
        // jump affects y
        if (Input.GetKey(_leftKeyCode)) dir.x -= 1;
        if (Input.GetKey(_rightKeyCode)) dir.x += 1;

        if (Input.GetKey(_forwardKeyCode)) dir.z += 1;
        if (Input.GetKey(_backwardKeyCode)) dir.z -= 1;
        
        if (Input.GetKeyDown(_jumpKeyCode)) dir.y += 1;

        return dir;
    }

}