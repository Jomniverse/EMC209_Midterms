using UnityEngine;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.UI;

public class MenuItem_Script : MonoBehaviour
{
    public Color hoverColor;
    public Color baseColor;
    public Image background;

    private void Start()
    {
        background.color = baseColor;

    }

    public void Select()
    {
        background.color = hoverColor;

    }
    public void Deselect()
    {
        background.color = baseColor;

    }
}
