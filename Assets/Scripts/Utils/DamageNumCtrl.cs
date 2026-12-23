using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageNumCtrl : MonoBehaviour
{
    public static DamageNumCtrl Instance;
    public DamageNum prefab;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
        } else
        {
            Instance = this;
        }
    }
    public void CreateNumber(float value, Vector3 location)
    {
        DamageNum damageNumber = Instantiate(prefab, location, transform.rotation, transform);
        damageNumber.SetValue(Mathf.RoundToInt(value));
    }
}
