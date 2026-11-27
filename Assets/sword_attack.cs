using TMPro;
using UnityEngine;
using UnityEngine.Experimental.AI;
using UnityEngine.InputSystem;

public class sword_attack : MonoBehaviour
{
    public thuoc_tinh thuoc_Tinh;
    public bool don1;
    public bool don2;
    public bool don3;
    public bool nho_don1_2=false;
    public bool nho_don1_3=false;
    public bool don1_2;
    public bool don1_3;
    public Animator anim;
    public Rigidbody rb;
    public float time;
    public float do_day_len_khi_chem;
    public AnimatorStateInfo animatorinfo;
    private RaycastHit hit;
    public Vector3 vitri_chuot;
    private Ray ray;
    public Vector3 huong_chem;
    public bool kh;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.GetComponentInChildren<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            if (Physics.Raycast(ray, out hit))
            {
                huong_chem = new Vector3(hit.point.x - thuoc_Tinh.rb.position.x, 0, hit.point.z - thuoc_Tinh.rb.position.z).normalized;
            }    
        }
        

        animatorinfo = anim.GetCurrentAnimatorStateInfo(0);
        if (!thuoc_Tinh.is_hit&&!thuoc_Tinh.death)
        {
            if (Input.GetMouseButtonDown(0) && !animatorinfo.IsName("sword_2") && !animatorinfo.IsName("sword_1") && !animatorinfo.IsName("sword_3") && nho_don1_2)
            {
                attack_1_2();
                reset_don();
            }
            else if (Input.GetMouseButtonDown(0) && !animatorinfo.IsName("sword_2") && !animatorinfo.IsName("sword_1") && !animatorinfo.IsName("sword_3") && nho_don1_3)
            {
                attack_1_3();
                reset_don();
            }
            if (animatorinfo.IsName("sword_1") || animatorinfo.IsName("sword_2") || animatorinfo.IsName("sword_3"))
            {
                kh = true;
            }
            else
            {
                thuoc_Tinh.cam_di_chuyen = false;
            }
            if(kh)
            {
                time += Time.deltaTime;
            }    
            if (Input.GetMouseButton(0) && don1 == false && don2 == false && don3 == false && nho_don1_2 == false && nho_don1_3 == false)
            {
                attack_1();
                reset_don();
            }
            else if (Input.GetMouseButtonDown(0) && animatorinfo.IsName("sword_1") && animatorinfo.normalizedTime >= 0.3f)
            {
                attack_2();
                reset_don();
            }
            else if (Input.GetMouseButtonDown(0) && animatorinfo.IsName("sword_2") && animatorinfo.normalizedTime >= 0.3f)
            {
                attack_3();
                reset_don();
            }
            if (time > 2)
            {
                nho_don1_2 = false;
                nho_don1_3 = false;
                don1 = false;
                don2 = false;
                don3 = false;
                time = 0;
                kh = false;
            }
            if (animatorinfo.IsName("sword_1") && animatorinfo.normalizedTime >= 0.95)
            {
                rb.linearVelocity = new Vector3(0, 0, 0);
                don1 = false;
                nho_don1_2 = true;
                nho_don1_3 = false;
            }
            else if (animatorinfo.IsName("sword_2") && animatorinfo.normalizedTime >= 0.95)
            {
                rb.linearVelocity = new Vector3(0, 0, 0);
                don2 = false;
                don1_2 = false;
                nho_don1_3 = true;
                nho_don1_2 = false;
            }
            else if (animatorinfo.IsName("sword_3") && animatorinfo.normalizedTime >= 0.95)
            {
                rb.linearVelocity = new Vector3(0, 0, 0);
                don3 = false;
                nho_don1_3 = false;
                don1_3 = false;
                //don1 = true;
            }
        }
        else
        {
            don1 = false;
            don2 = false;
            don3 = false;
            nho_don1_2 = false;
            nho_don1_3 = false;
            don1_2 = false;
            don1_3 = false;
        } 
            
    }
    public void reset_don()
    {
        time = 0;
        kh = false;
    }
    public void attack_1()
    {
        thuoc_Tinh.rb.rotation = Quaternion.LookRotation(huong_chem);
        rb.linearVelocity = new Vector3(0, 0, 0);
        don1 = true;
        thuoc_Tinh.cam_di_chuyen = true;
        rb.AddForce(transform.forward*do_day_len_khi_chem, ForceMode.VelocityChange);
    }
    public void attack_2()
    {
        thuoc_Tinh.rb.rotation = Quaternion.LookRotation(huong_chem);
        rb.linearVelocity = new Vector3(0, 0, 0);
        don2 = true;
        thuoc_Tinh.cam_di_chuyen = true;
        rb.AddForce(transform.forward * (do_day_len_khi_chem+0.5f), ForceMode.VelocityChange);
    }
    public void attack_3()
    {
        
        thuoc_Tinh.rb.rotation = Quaternion.LookRotation(huong_chem);
        rb.linearVelocity = new Vector3(0, 0, 0);
        don3 = true;
        thuoc_Tinh.cam_di_chuyen = true;
        rb.AddForce(transform.forward * (do_day_len_khi_chem+1), ForceMode.VelocityChange);
    }
    public void attack_1_2()
    {
        
        thuoc_Tinh.rb.rotation = Quaternion.LookRotation(huong_chem);
        rb.linearVelocity = new Vector3(0, 0, 0);
        don1_2 = true;
        thuoc_Tinh.cam_di_chuyen = true;
        rb.AddForce(transform.forward * (do_day_len_khi_chem+0.5f), ForceMode.VelocityChange);
    }
    public void attack_1_3()
    {
        
        thuoc_Tinh.rb.rotation = Quaternion.LookRotation(huong_chem);
        rb.linearVelocity = new Vector3(0, 0, 0);
        don1_3 = true;
        thuoc_Tinh.cam_di_chuyen = true;
        rb.AddForce(transform.forward * (do_day_len_khi_chem + 1), ForceMode.VelocityChange);
    }

}
