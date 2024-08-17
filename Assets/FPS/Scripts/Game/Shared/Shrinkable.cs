using UnityEngine;

public class Shrinkable : MonoBehaviour
{
    private Vector3 m_OriginalScale;

    private void Awake()
    {
        m_OriginalScale = transform.localScale;
    }

    public void Scale(float inPercentScale)
    {
        transform.localScale = m_OriginalScale * (inPercentScale/100f);
    }
}
