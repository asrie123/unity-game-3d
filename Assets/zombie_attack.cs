using Unity.Jobs;
using UnityEngine;

public class zombie_attack : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public chase_player chase;
    public GameObject player;
    public float day_lui;
    public float hat_tung;
    public thuoc_tinh thuoc_tinh_player;
    public bool hit;
    public float hit_box;
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        thuoc_tinh_player = player.GetComponent<thuoc_tinh>();
    }

    // Update is called once per frame
    void Update()
    {
       
        if (chase.meet_player && chase.goc_player<=chase.goc_gap)
        {
            hit = true;
        }
        if (chase.khoang_cach_player > hit_box)
        {
            hit = false;
        }
        if (!thuoc_tinh_player.mien_dame)
        {
            if (!chase.thuoc_Tinh_Quai.is_choang)
            {
                if ((hit && chase.khoang_cach_player <= chase.thuoc_Tinh_Quai.hit_box_than )|| chase.khoang_cach_player <= 1)
                {
                    deal_dame();
                }
            }
        }
        if (thuoc_tinh_player.is_hit)
        {
            chase.huong_dichuyen.y = 0;
        }
    }
    public void deal_dame()
    {
        thuoc_tinh_player.hp_hien_tai -= chase.thuoc_Tinh_Quai.sat_thuong_hientai;
        thuoc_tinh_player.rb.AddForce(Vector3.up * hat_tung, ForceMode.Impulse);
        thuoc_tinh_player.rb.linearVelocity = chase.huong_dichuyen_ko_khoa * day_lui;
        thuoc_tinh_player.is_hit = true;
    }    
}
