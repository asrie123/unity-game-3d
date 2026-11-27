using UnityEngine;

public class sword_deal_dame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public BoxCollider box;
    public bool hit_trung;
    public thuoc_tinh_quai ke_dich;
    public sword sword_deal_Dame;
    public float so_lan = 0;
    void Start()
    {
        sword_deal_Dame = gameObject.GetComponentInParent<sword>();
    }

    // Update is called once per frame
    void Update()
    {
        if (sword_deal_Dame.sword_attack.animatorinfo.IsName("sword_1") )
        {
            if (sword_deal_Dame.sword_attack.animatorinfo.normalizedTime>0.4f)
                box.enabled = true;
        }
        else if (sword_deal_Dame.sword_attack.animatorinfo.IsName("sword_2"))
        {
            if (sword_deal_Dame.sword_attack.animatorinfo.normalizedTime > 0.6)
                box.enabled = true;
        }
        else if ( sword_deal_Dame.sword_attack.animatorinfo.IsName("sword_3"))
        {
            if (sword_deal_Dame.sword_attack.animatorinfo.normalizedTime > 0.6f)
                box.enabled = true;
        }
        else
        {
            box.enabled = false;
        }
        if (hit_trung)
        {
            ke_dich.is_hit = true;
            ke_dich.rb.linearDamping = 5f;
            ke_dich.hp_hientai -= sword_deal_Dame.thuoc_Tinh.dame_vatly;
            ke_dich.rb.linearVelocity = Vector3.zero;
            ke_dich.rb.AddForce(sword_deal_Dame.thuoc_Tinh.rb.transform.forward * sword_deal_Dame.daylui,ForceMode.VelocityChange);
            hit_trung = false;
            
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("enemy"))
        {
            hit_trung = true;
            ke_dich = other.gameObject.GetComponent<thuoc_tinh_quai>();
        }
    }
}
