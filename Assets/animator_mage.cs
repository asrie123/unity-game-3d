using UnityEngine;

public class animator_mage : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public animator_quai anim;
    public bool attack;
    public mage_attack mage_Attack;
    public AnimatorStateInfo animinfo;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        animinfo = anim.anim.GetCurrentAnimatorStateInfo(0);
        anim.anim.SetBool("attack_1", mage_Attack.thi_trien_animation);
        if (animinfo.IsName("attack_1"))
        {
            anim.anim.SetBool("dichuyen", false);
            anim.anim.SetBool("bi_hit", false);
        }

    }
}
