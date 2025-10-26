using UnityEngine;

public class VisualConnection : MonoBehaviour
{
    private VisualNode a;
    private VisualNode b;
    public LineRenderer Line;
    void Start()
    {
        
    }
    public void Initialize(VisualNode nodeA, VisualNode nodeB)
    {
        a = nodeA;
        b = nodeB;

        UpdateLine();
    }
    public void UpdateLine()
    {
        if (a == null || b == null) return;
        Line.SetPosition(0, a.transform.position);
        Line.SetPosition(1, b.transform.position);
    }
}
