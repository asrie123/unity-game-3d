using TMPro;
using UnityEngine;

public class RESPAWN_MAIN : MonoBehaviour
{
    public thuoc_tinh thuoc_Tinh;
    public float time_hoi_sinh_bd;
    public float time_hoi_sinh_ht;
    public GameObject player;
    public bool hoisinh;
    private float time = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        time_hoi_sinh_ht = time_hoi_sinh_bd;
    }

    // Update is called once per frame
    void Update()
    {
        if(thuoc_Tinh.death)
        {
            time_hoi_sinh_ht -= Time.deltaTime;
            thuoc_Tinh.cam_di_chuyen = true;
            if(time_hoi_sinh_ht<=0)
            {
                thuoc_Tinh.transform.position = new Vector3(0, 1f, 0);
                thuoc_Tinh.transform.rotation = Quaternion.Euler(0, 0, 0);
                thuoc_Tinh.reset_stat();
              
                thuoc_Tinh.rb.WakeUp();
                time_hoi_sinh_ht = time_hoi_sinh_bd;
                
                thuoc_Tinh.death = false;
                hoisinh = true;
            }
        }
        if(hoisinh)
        {
            thuoc_Tinh.hoisinh = true;
            time -= Time.deltaTime;
        }
        if(time<=0)
        {
            hoisinh = false;
            time = 1;
        }
    }
}
