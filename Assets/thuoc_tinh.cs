using System;
using UnityEngine;

public class thuoc_tinh : MonoBehaviour
{
    public float tocdo;
    public float dame_vatly;
    public float hp_toi_da;
    public float hp_hien_tai;
    public Rigidbody rb;
    public bool dang_move;
    public bool mien_dame;
    public float thoi_gian_mien_dame_bd;
    private float thoi_gian_mien_dame_ht;
    public bool cam_di_chuyen;
    public bool is_hit;
    public float tocdo_roi;
    public float fallspeed;
    public bool death;
    public bool hoisinh;
    public Vector3 he_so_roi=Vector3.zero;
    public float toc_doheal_normal;
    public float toc_doheal_super;
    public float time_active_normal_heal=1;
    public float time_active_super_heal=10;
    public float luong_heal=0;
    public bool is_super_heal;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        hp_hien_tai = hp_toi_da;
        thoi_gian_mien_dame_ht = thoi_gian_mien_dame_bd;

    }

    // Update is called once per frame
    void Update()
    {
        if (hp_hien_tai <= 0)
        {
            hp_hien_tai = 0;
        }
        tocdo_roi = rb.linearVelocity.y;
        if (is_hit&&!death)
        {
            he_so_roi += Vector3.down * fallspeed * Time.deltaTime;
            cam_di_chuyen = true;
            mien_dame = true;
            if (rb.linearVelocity.y == 0&&!death)
            {
                is_hit = false;
                cam_di_chuyen = false;
                he_so_roi = Vector3.zero;
            }
            if (rb.linearVelocity.y < 0)
            {
                rb.AddForce(he_so_roi, ForceMode.Acceleration);
            }

        }
      
        het_thoi_gian_mien_nhiem_dame();
        if(hp_hien_tai<=0)
        {
            death = true;
        }
        else
        {
            death = false;
        }
    }
    public void FixedUpdate()
    {
        heal();
    }
    public void het_thoi_gian_mien_nhiem_dame()
    {
        if (mien_dame == true)
        {
            thoi_gian_mien_dame_ht -= Time.deltaTime;
            if (thoi_gian_mien_dame_ht <= 0)
            {
                mien_dame = false;
                thoi_gian_mien_dame_ht = thoi_gian_mien_dame_bd;
            }
        }
    }
    public void reset_stat()
    {
        hp_hien_tai = hp_toi_da;
        cam_di_chuyen = false;
        is_hit = false;
    }
    public void heal()
    {
        if(hp_hien_tai<hp_toi_da&&!death)
        {
            time_active_normal_heal -= Time.fixedDeltaTime;
            if (time_active_normal_heal<=0&&time_active_super_heal>0)
            {
                luong_heal = (float)Math.Round(toc_doheal_normal * hp_toi_da,1);
                hp_hien_tai = hp_hien_tai + luong_heal;
                hp_hien_tai = (float)Math.Round(hp_hien_tai, 1);
                if (hp_hien_tai>=hp_toi_da)
                {
                    hp_hien_tai = hp_toi_da;
                }
                
                

            }
            if (time_active_normal_heal<=0)
            {
                time_active_normal_heal = 1;
                time_active_super_heal -= 1;
            }
            if(time_active_super_heal<=0&&time_active_normal_heal==1)
            {
                luong_heal = luong_heal = (float)Math.Round(toc_doheal_super * hp_toi_da, 1);
                hp_hien_tai = hp_hien_tai + luong_heal;
                hp_hien_tai = (float)Math.Round(hp_hien_tai, 1);
                if (hp_hien_tai >= hp_toi_da)
                {
                    hp_hien_tai = hp_toi_da;
                }
                is_super_heal = true;
            }
            if(is_hit)
            {
                time_active_super_heal = 10;
                is_super_heal = false;
            }    
        }    
    }    
}
