using Unity.Jobs;
using UnityEngine;

public class chase_player : MonoBehaviour
{
    public float pham_vi_truy_duoi;
    public thuoc_tinh_quai thuoc_Tinh_Quai;
    public float khoang_cach_player;
    public bool meet_player = true;
    public float goc_gap = 45f;
    public float goc_player;
    public bool chase;
    public float pham_vi_nhin;
    public Transform transform_player;
    public thuoc_tinh player;
    public Vector3 huong_dichuyen;
    public Vector3 huong_dichuyen_ko_khoa;
    public bool attack;
    public Vector3 vitri_bd;
    public float khoang_cach_spawm;
    public Vector3 huong_dichuyen_spawm;
    public bool tro_ve;
    public float kich_hoat;
    private 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject nguoi_choi = GameObject.FindWithTag("Player");
        transform_player = nguoi_choi.transform;
        player = nguoi_choi.GetComponent<thuoc_tinh>();
    }

    // Update is called once per frame
    void Update()
    {
        
        if (khoang_cach_player <= pham_vi_nhin)
        {
            meet_player = true;
            huong_dichuyen_ko_khoa = (transform_player.position - thuoc_Tinh_Quai.rb.transform.position).normalized;
            huong_dichuyen = new Vector3(huong_dichuyen_ko_khoa.x, 0, huong_dichuyen_ko_khoa.z);
            goc_player = Vector3.Angle(thuoc_Tinh_Quai.rb.transform.forward, huong_dichuyen);
        }
        
        if (meet_player && goc_player <= goc_gap&&!player.death)
        {
            chase = true;
        }
        if (thuoc_Tinh_Quai.is_choang)
        {
            thuoc_Tinh_Quai.rb.linearVelocity = Vector3.zero;
        } 
        if (thuoc_Tinh_Quai.is_hit&&!player.death)
        {
            chase = true;
        }
        if (chase==true&&!thuoc_Tinh_Quai.is_choang&&!attack)
        {
            
            thuoc_Tinh_Quai.rb.linearVelocity = huong_dichuyen * thuoc_Tinh_Quai.toc_do_hientai;
            thuoc_Tinh_Quai.rb.transform.rotation = Quaternion.LookRotation(huong_dichuyen);
            if (khoang_cach_player>pham_vi_truy_duoi||khoang_cach_player<thuoc_Tinh_Quai.hit_box_than)
            {
                chase = false;
            }    
        }
        
        if (chase==false||attack)
        {
            thuoc_Tinh_Quai.rb.linearVelocity = Vector3.zero;
        }
        if (thuoc_Tinh_Quai.death||player.death)
        {
            meet_player = false;
            chase = false;
        }
    }
    private void FixedUpdate()
    {
        khoang_cach_player = Vector3.Distance(transform_player.position, thuoc_Tinh_Quai.rb.transform.position);
 
        if (!chase&&khoang_cach_player > pham_vi_truy_duoi)
        {
            thuoc_Tinh_Quai.reset_stat();
            transform.localPosition = Vector3.zero;
            transform.localRotation = Quaternion.Euler(0, 0, 0);
        }
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, pham_vi_nhin);
    }
}
