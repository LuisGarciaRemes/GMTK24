using System;
using System.Collections;
using System.Collections.Generic;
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
        if(onCrushed == null && onNotCrushed == null)
            return;
        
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
                onCrushed?.Invoke();
            }
            else
            {
                onNotCrushed?.Invoke();
            }
        }
    }
}
