using System;
using System.Collections;
using System.Collections.Generic;
using Unity.FPS.Gameplay;
using UnityEngine;
using UnityEngine.Events;

public class CrushingHazard : MonoBehaviour
{
    [SerializeField]
    private PlayerChecker[] m_Checkers;
    
    public Action onCrushed;
    public Action onNotCrushed;

    private void Update()
    {
        var crush = true;
        var inside = true;
        foreach (var checker in m_Checkers)
        {
            crush &= checker.PassedCheck();
            inside &= checker.IsPlayerInside;
        }
        if (inside)
        {
            if(crush)
            {
                if (onCrushed != null)
                {
                    onCrushed.Invoke();
                }
                else
                {
                    PlayerCharacterController.activePlayer.Kill();
                }
            }
            else
            {
                onNotCrushed?.Invoke();
            }
        }
    }
}
