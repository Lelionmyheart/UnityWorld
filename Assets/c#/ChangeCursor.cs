using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ChangeCursor : MonoBehaviour
{
    // Start is called before the first frame update
    public Sprite normalCursor;
    public Sprite hitCursor;
    public Image hammerImage;
    void Start()
    {
        Cursor.visible=false;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(0))
        {
            hammerImage.sprite = hitCursor;
        }
        else 
        {
            hammerImage.sprite = normalCursor;
         }
        hammerImage.rectTransform.position = Input.mousePosition;
    }
}
