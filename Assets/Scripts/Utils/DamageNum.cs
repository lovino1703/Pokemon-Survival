using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DamageNum : MonoBehaviour
{
    [SerializeField] private TMP_Text damageTxt;
    private float floatSpeed;
    // Start is called before the first frame update
    void Start()
    {
        floatSpeed = Random.Range(0.1f, 1.5f);
        Destroy(gameObject, 1);
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * floatSpeed;
    }

    public void SetValue (int value)
    {
        damageTxt.text = value.ToString();
    }
}
