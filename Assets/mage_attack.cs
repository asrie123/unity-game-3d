
using UnityEngine;

public class mage_attack : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public chase_player chase;
    public GameObject player;
    public float day_lui;
    public float hat_tung;
    public thuoc_tinh thuoc_tinh_player;
    public bool hit=false;
    public float tam_danh;
    public float cooldown;
    public GameObject khoibang;
    public bool tinh_toan_xong;
    public float thoigian_hoichieu_1;
    public bool thi_trien_animation;
    void Start()
    {
        khoibang.SetActive(false);
        player = GameObject.FindWithTag("Player");
        thuoc_tinh_player = player.GetComponent<thuoc_tinh>();
        transform.localRotation = Quaternion.identity;
    }

    // Update is called once per frame
    void Update()
    {
        if (chase.meet_player&&chase.goc_player<=chase.goc_gap && chase.khoang_cach_player<=tam_danh)
        {
            hit = true;
        }
        else
        {
            hit = false;
        }
        if (!thuoc_tinh_player.mien_dame)
        {
            if (!chase.thuoc_Tinh_Quai.is_choang)
            {
                if (hit&&cooldown<=0)
                {
                    thi_trien_animation = true;
                    skill1();
                    cooldown= thoigian_hoichieu_1 ;
                }
            }
        }
        if (cooldown>0)
        {
            hoichieu();
        }
        if (thuoc_tinh_player.is_hit)
        {
            chase.huong_dichuyen.y = 0;
        }

    }
    public void skill1()
    {
        chase.attack = true;
        tinh_toan_xong = true;
        khoibang.SetActive(true);
    }
    public void hoichieu()
    {
        cooldown -= Time.deltaTime;
    }
}
