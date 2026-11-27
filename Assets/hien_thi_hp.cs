using System;
using TMPro;
using Unity.Mathematics;
using UnityEngine;

public class hien_thi_hp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public thanh_hp thanh_HP;
    public TextMeshProUGUI text;   
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        text.SetText(thanh_HP.thuoc_Tinh.hp_hien_tai + "/" + thanh_HP.thuoc_Tinh.hp_toi_da+"     "+thanh_HP.thuoc_Tinh.luong_heal+"Hp/s");
    }
}
