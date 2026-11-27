using Unity.Jobs;
using Unity.VisualScripting;
using UnityEngine;

public class ice_deal_dame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public mage_attack mage_Attack;
    public Rigidbody rb;
    public BoxCollider box;
    public float delay_time = 1;
    public float toc_do;
    public float lan1 = 0;
    public float lan2 = 0;
    public bool huy_ice=false;
    public float time_despawn=3;
    public Vector3 vitri_hit;
    public animator_mage anim;
    void Start()
    {
        box.enabled=false;
    }

    // Update is called once per frame
    void Update()
    {
        if (delay_time >= 0)
        {
            delay_time -= Time.deltaTime;
        }
        if (mage_Attack.tinh_toan_xong)
        {
            mage_Attack.tinh_toan_xong = false;
        }
        if (delay_time <= 0.5 && delay_time >= 0)
        {
            vitri_hit = mage_Attack.thuoc_tinh_player.transform.position;
        }
        transform.position = new Vector3(vitri_hit.x,transform.position.y,vitri_hit.z);
        transform.rotation = Quaternion.Euler(0, 0, 0);
        
        
        if (delay_time < 0 && transform.position.y< 0&&huy_ice==false)
        {
            rb.linearVelocity = Vector3.up * toc_do;
            lan1 += 1;
            mage_Attack.chase.thuoc_Tinh_Quai.rb.linearVelocity = Vector3.zero;
        }
        if (transform.position.y >= 0 && huy_ice == false)
        {
            lan2 += 1;
            rb.linearVelocity = Vector3.zero;
            box.enabled = true;
            gameObject.SetActive(true);
            huy_ice = true;
        }
        if (huy_ice)
        {
            if (anim.animinfo.IsName("attack_1") && anim.animinfo.normalizedTime >= 0.95)
            {
                mage_Attack.thi_trien_animation = false;

            }
            if(!anim.animinfo.IsName("attack_1"))
            {
                mage_Attack.chase.attack = false;
            }
            despawn_ice();
            
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            ice_dealdame();
        }
    }
    void ice_dealdame()
    {
        mage_Attack.thuoc_tinh_player.hp_hien_tai -= mage_Attack.chase.thuoc_Tinh_Quai.sat_thuong_hientai;
        mage_Attack.thuoc_tinh_player.rb.AddForce(Vector3.up * mage_Attack.hat_tung, ForceMode.VelocityChange);
        mage_Attack.thuoc_tinh_player.rb.linearVelocity = mage_Attack.chase.huong_dichuyen_ko_khoa * mage_Attack.day_lui;
        mage_Attack.thuoc_tinh_player.is_hit = true;
    }    
    void despawn_ice()
    {   
        
        time_despawn -= Time.deltaTime;
        if (time_despawn <= 0)
        {
            
            box.enabled = false;
            rb.linearVelocity = Vector3.down * toc_do;
            if (transform.position.y <= -8f)
            {

                transform.position = new Vector3(transform.position.x, -14f, transform.position.z);
                rb.linearVelocity = Vector3.zero;
                delay_time = 1;
                time_despawn = 3;
                huy_ice = false;
                gameObject.SetActive(false);

            }
        }


    }
}
