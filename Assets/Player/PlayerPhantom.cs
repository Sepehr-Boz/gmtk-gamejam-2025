using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerPhantom : MonoBehaviour{
    [SerializeField] private PlayerController _controller;
    private List<PlayerAction> _actions =  new();
    private int _actionIndex = 0;
    

    //--------------------------------------------------------------------------------------------------//        

    public void SetActions(IEnumerable<PlayerAction> actions){
        _actions.Clear();
        foreach (PlayerAction act in actions){
            _actions.Add(act);
        }
    }

    public void Begin(){
        // _hasStarted = true;
        _actionIndex = 0;
        StartCoroutine(PlayActions());
    }


    private IEnumerator PlayActions(){
        PlayerAction currentPAction;
        while (true){
            if (_actionIndex >= _actions.Count){
                _actionIndex = 0;
                _controller.ResetPlayer();
            }

            currentPAction = _actions[_actionIndex++];
            
            yield return new WaitForSeconds(currentPAction.timeBeforeAction);
            currentPAction.action.Invoke(_controller);
        }
    }

    //--------------------------------------------------------------------------------------------------//    
}