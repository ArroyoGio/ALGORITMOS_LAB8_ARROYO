
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class VisualNode : MonoBehaviour
{
    public TextMeshPro valueText;

    public void Initialize<T>( string value)
    {
        valueText.text = value;
    }
}
