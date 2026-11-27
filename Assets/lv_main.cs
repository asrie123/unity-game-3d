using System;
using UnityEngine;

public class lv_main : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float[] lv_up={0,30,60,100,200,400,700,1000};
    public float exp_gain = 0;
    public int lv_hientai;
    public int start = 0;
    public bool gain_exp;
    public float huy_thoigian=1;
    public thuoc_tinh thuoc_Tinh;
    public float lv_tieptheo;
    public float[] hp_lv = { 0, 0, 0, 0, 0, 0, 0,0 };
    public float[] st_lv = { 0, 0, 0, 0, 0, 0, 0, 0 };

    void Start()
    {
        exp_gain = 0;
        lv_hientai = 1;
        if (thuoc_Tinh.is_super_heal)
        {
            thuoc_Tinh.luong_heal = thuoc_Tinh.luong_heal = (float)Math.Round(thuoc_Tinh.toc_doheal_super * thuoc_Tinh.hp_toi_da, 1);
        }
        else thuoc_Tinh.luong_heal = thuoc_Tinh.luong_heal = (float)Math.Round(thuoc_Tinh.toc_doheal_normal * thuoc_Tinh.hp_toi_da, 1);
        if (start < lv_up.Length - 1)
        {
            lv_tieptheo = lv_up[1];
        }
        for (int i=0;i<lv_up.Length;i++)
        {
            hp_lv[i] =Mathf.RoundToInt(thuoc_Tinh.hp_toi_da *(1 + 0.2f*i));
            st_lv[i]= Mathf.RoundToInt(thuoc_Tinh.dame_vatly * (1 + 0.2f*i));
        }    
    }

    // Update is called once per frame
    void Update()
    {
    }
    public void FixedUpdate()
    {
        if (gain_exp)
        {
            for (int i = start; i < lv_up.Length; i++)
            {
                if (exp_gain <= lv_up[i])
                {
                    lv_hientai = i + 1;
                    if (i != start)
                    {
                        exp_gain = 0;
                        thuoc_Tinh.hp_toi_da =hp_lv[i];
                        thuoc_Tinh.hp_hien_tai = thuoc_Tinh.hp_toi_da;
                        thuoc_Tinh.dame_vatly =st_lv[1];
                        if(thuoc_Tinh.is_super_heal)
                        {
                            thuoc_Tinh.luong_heal = thuoc_Tinh.luong_heal = (float)Math.Round(thuoc_Tinh.toc_doheal_super * thuoc_Tinh.hp_toi_da, 1);
                        }
                        else thuoc_Tinh.luong_heal = thuoc_Tinh.luong_heal = (float)Math.Round(thuoc_Tinh.toc_doheal_normal * thuoc_Tinh.hp_toi_da, 1);
                        if(start<lv_up.Length-1)
                        {
                            lv_tieptheo = lv_up[start + 1];
                        }
                    }
                    start = i;
                    break;
                }
            }
            huy_thoigian -= Time.fixedDeltaTime;

        }
        if(huy_thoigian<=0)
        {
            gain_exp = false;
            huy_thoigian = 1;
        }

    }
}
