using System;
using Unity.FPS.Gameplay;
using UnityEngine;
using UnityEngine.Experimental.GlobalIllumination;

public class TurnDoorPowerOn : MonoBehaviour
{
    [SerializeField] private DoubleSlidingDoorController m_Door;
    [SerializeField] private Transform m_Text;
    [SerializeField] private Light[] m_Lights;
    [SerializeField] private MeshRenderer[] m_Meshes;
    [SerializeField] private Color m_EnabledColor;
    [SerializeField] private float m_MinScale;
    private void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Player") && PlayerCharacterController.activePlayer.playerScale >= m_MinScale)
        {
            if (Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.JoystickButton3))
            {
                m_Door.enabled = true;
                enabled = false;
                foreach (var light in m_Lights)
                {
                    light.color = m_EnabledColor;
                }
                foreach (var mesh in m_Meshes)
                {
                    mesh.material.color = m_EnabledColor;
                }
            }
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            m_Text.gameObject.SetActive(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            m_Text.gameObject.SetActive(false);
        }
    }
}
