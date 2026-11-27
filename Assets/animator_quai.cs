
using UnityEngine;

public class animator_quai : MonoBehaviour
{
    public Animator anim;
    public chase_player chase;
    public bool reset_tu_the_hit=true;
    public float so_lan;
    public bool attack;
    public AnimatorStateInfo animatorState;
// Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        animatorState = anim.GetCurrentAnimatorStateInfo(0);
        if (chase.chase == true||chase.tro_ve)
        {
            anim.SetBool("dichuyen", true);
        }
        else anim.SetBool("dichuyen", false);
        if (chase.thuoc_Tinh_Quai.is_choang)
        {
            anim.SetBool("bi_hit", true);
        }
        else anim.SetBool("bi_hit", false);
        if (animatorState.IsName("bi_hit")&&chase.thuoc_Tinh_Quai.is_hit&&reset_tu_the_hit)
        {
            reset_tu_the_hit = false;
            anim.CrossFade("bi_hit", 0.1f, 0,0);
            so_lan += 1;
        }
        if (chase.thuoc_Tinh_Quai.is_choang&&!chase.thuoc_Tinh_Quai.is_hit)
        {
            reset_tu_the_hit = true;
        }
    }
}
