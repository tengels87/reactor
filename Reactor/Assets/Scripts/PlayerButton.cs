using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PlayerButton : MonoBehaviour
{
    public Button buttonRef;
    public Image imageRef;

    void Awake()
    {
        reset();
    }

    void Update()
    {
        
    }

    public void reset() {
        imageRef.color = Color.white;
    }

    public void setGreen() {
        imageRef.color = Color.green;
    }

    public void setRed() {
        imageRef.color = Color.red;
    }
}
