using UnityEngine;

public class CubeLogger : MonoBehaviour
{
    public void WriteLog(int i)
    {
        Debug.Log($"Created cube {i}", this);
    }
}
