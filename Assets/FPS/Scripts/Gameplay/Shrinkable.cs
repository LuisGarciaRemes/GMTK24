using Unity.FPS.Gameplay;
using UnityEngine;

public class Shrinkable : MonoBehaviour
{
    private Vector3 m_OriginalScale;
    
    private CharacterController m_Controller;
    private float m_OriginalHeight;
    private float m_OriginalRadius;
    private float m_OriginalStepOffset;
    
    private PlayerCharacterController m_Player;
    private float m_OGGravity;
    private float m_OGSpeedGround;
    private float m_OGSpeedAir;
    private float m_OGJumpForce;
    private float m_OGAccAir;

    private Rigidbody m_RB;
    private float m_CurrScale = 1f;

    private void Awake()
    {
        m_OriginalScale = transform.localScale;
        m_Controller = GetComponent<CharacterController>();
        if (m_Controller)
        {
            m_OriginalHeight = m_Controller.height;
            m_OriginalRadius = m_Controller.radius;
            m_OriginalStepOffset = m_Controller.stepOffset;
        }
        m_Player = GetComponent<PlayerCharacterController>();
        if (m_Player)
        {
            m_OGGravity = m_Player.gravityDownForce;
            m_OGSpeedGround= m_Player.maxSpeedOnGround;
            m_OGSpeedAir= m_Player.maxSpeedInAir;
            m_OGJumpForce= m_Player.jumpForce;
            m_OGAccAir= m_Player.accelerationSpeedInAir;
        }

        m_RB = GetComponent<Rigidbody>();
    }

    public void Scale(float inPercentScale)
    {
        var scale = (inPercentScale / 100f);
        var changed = m_CurrScale != scale;
        m_CurrScale = scale;
        if (m_Controller && m_Player)
        {
            PlayerCharacterController.activePlayer.playerScale = scale;
            m_Player.Scale(m_OGGravity*scale,m_OGSpeedGround*scale,m_OGSpeedAir *scale,m_OGAccAir*scale,m_OGJumpForce*scale, m_OriginalHeight * scale,m_OriginalRadius * scale, m_OriginalStepOffset * scale);
        }
        else
        {
            transform.localScale = m_OriginalScale * scale;
        }

        if (m_RB && changed)
        {
            m_RB.useGravity = true;
        }
    }
}
