using JetBrains.Annotations;
using Unity.VisualScripting;
using UnityEngine;

public class thuoc_tinh_quai : MonoBehaviour
{
    public float toc_do;
    public float toc_do_hientai;
    public float hp_toida;
    public float hp_hientai;
    public float sat_thuong_toida;
    public float sat_thuong_hientai;
    public float hit_box_than;
    public Rigidbody rb;
    public lv_quai lv;
    public bool is_hit;
    public bool is_choang;
    public float time_resist_don;
    public float resist_don;
    public float time_choang_1don_bd;
    private float time_choang_1don_ht;
    public float time_choang;
    private float time_check_hit;
    public Vector3 vi_tri_bd;
    public bool death;
     // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        sat_thuong_hientai = sat_thuong_toida;
        hp_hientai = hp_toida;
        toc_do_hientai = toc_do;
        time_choang_1don_bd = time_choang_1don_bd*(1 - resist_don);
        time_choang_1don_ht = time_choang_1don_bd;
        vi_tri_bd = transform.position;
        hp_toida = Mathf.RoundToInt(hp_toida * (1 + 0.1f *lv.lv));
        hp_hientai = hp_toida;
        sat_thuong_toida = Mathf.RoundToInt(sat_thuong_toida * (1 + 0.1f *lv.lv));
        sat_thuong_hientai = sat_thuong_toida;
        lv.exp = lv.exp * (1 + 0.2f * lv.lv);

    }

    // Update is called once per frame
    void Update()
    {
        if (is_choang)
        {
            time_choang += Time.deltaTime;
        }
        if (time_choang>=time_resist_don)
        {
            is_hit = false;
            is_choang = false;
            time_choang = 0;
        }
        if (is_choang)
        {
            rb.linearVelocity = Vector3.zero;
            time_choang_1don_ht -= Time.deltaTime;
        }
        else
        {
            rb.linearDamping = 0;
        }
        if (time_choang_1don_ht <= 0)
        {
            is_choang = false;
            time_choang_1don_ht = time_choang_1don_bd;
        }
        chuyen_dong_sau_khi_bi_hit();
        if (hp_hientai<=0)
        {
            lv.tang_exp();
            die();
        }    
    }
    void chuyen_dong_sau_khi_bi_hit()
    {
        if (is_hit)
        {
            is_choang = true;
            
        }
            
    }
    private void FixedUpdate()
    {
        if (is_hit)
        {
            time_check_hit+= Time.fixedDeltaTime;
            if (time_check_hit>0.1&&rb.linearVelocity == Vector3.zero)
            {
                is_hit = false;
                time_check_hit = 0;
            }    
        }
    }
    void die()
    {
        death = true;
        gameObject.SetActive(false);
    }
    public void reset_stat()
    {
        hp_hientai = hp_toida;
        is_hit = false;
        is_choang = false;
        time_choang = 0;
    }

}
