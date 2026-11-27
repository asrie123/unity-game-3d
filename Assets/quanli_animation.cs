using UnityEngine;

public class quanli_animation : MonoBehaviour
{
    public thuoc_tinh thuoc_Tinh;
    public Animator anim;
    public sword_attack sword_Attack;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.GetComponentInChildren<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        if (thuoc_Tinh.dang_move&&thuoc_Tinh.cam_di_chuyen==false)
        {
            anim.SetFloat("tocdo", 1);
        }
        else anim.SetFloat("tocdo", -1);
        anim.SetBool("sword_1", sword_Attack.don1);
        anim.SetBool("sword_2", sword_Attack.don2);
        anim.SetBool("sword_3", sword_Attack.don3);
        anim.SetBool("sword_1.2", sword_Attack.don1_2);
        anim.SetBool("sword_1.3", sword_Attack.don1_3);
    }
}

