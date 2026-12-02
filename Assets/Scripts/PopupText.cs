using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PopupText : MonoBehaviour
{
    public TMP_Text textObject;
    public Image image;
    public float spawnTime;
    public Color startColor, startColorText;

    public float lifeTime = 8f;

    private void Awake()
    {
        spawnTime = Time.time;
        startColor = image.color;
        startColorText = textObject.color;
    }

    private void Update()
    {
        transform.position += new Vector3(0, 10f, 0) * Time.deltaTime;

        if(Time.time - spawnTime > lifeTime / 3)
        {
            float newAlpha = Mathf.Lerp(startColor.a, 0f, (Time.time-spawnTime - (lifeTime / 3)) / (lifeTime/3) );
            image.color = new Color(startColor.r, startColor.g, startColor.b, newAlpha);
            textObject.color = new Color(startColorText.r, startColorText.g, startColorText.b, newAlpha);
        }

        if (Time.time - spawnTime > lifeTime)
        {
            Destroy(gameObject);
        }
    }


}
