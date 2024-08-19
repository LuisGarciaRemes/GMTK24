using System.Collections;
using System.Collections.Generic;
using Unity.FPS.Gameplay;
using UnityEngine;

public class PlayerChecker : MonoBehaviour
{
	[SerializeField] private float m_TargetScale = 0f;
	[SerializeField] private CheckType m_CheckType = CheckType.NoCheck;
	
	private enum CheckType
	{
		NoCheck,
		LessOrEqual,
		GreaterOrEqual
	}

	private bool m_PlayerInside = false;
	public bool IsPlayerInside => m_PlayerInside;

	public bool PassedCheck()
	{
		switch (m_CheckType)
		{
			case CheckType.NoCheck:
				return true;
			case CheckType.LessOrEqual:
				if (PlayerCharacterController.activePlayer.playerScale <= m_TargetScale)
					return true;
				break;
			case CheckType.GreaterOrEqual:
				if (PlayerCharacterController.activePlayer.playerScale >= m_TargetScale)
					return true;
				break;
		}
		return false;
	}

	void OnTriggerEnter(Collider other)
	{
		if (other.CompareTag("Player"))
		{
			m_PlayerInside = true;
		}
	}

	void OnTriggerStay(Collider other) {
    		
	}
    
	void OnTriggerExit(Collider other) {
		if (other.CompareTag("Player"))
		{
			m_PlayerInside = false;
		}
	}
}
