using Unity.Jobs;
using UnityEngine;

public class spawn_quai : MonoBehaviour
{
    public thuoc_tinh_quai thuoc_Tinh;
    public RESPAWN_MAIN main;
    public float time_hoi_sinh_bd;
    public float time_hoi_sinh_ht;
    public GameObject quai;
    public chase_player chase;
    public bool kich_hoat;
    public float solan;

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
            chase.meet_player = false;
            chase.chase = false;
            thuoc_Tinh.reset_stat();
            time_hoi_sinh_ht -= Time.deltaTime;
            if(time_hoi_sinh_ht<=0)
            {
                quai.transform.localPosition = new Vector3(0, 0, 0);
                quai.transform.localRotation = Quaternion.Euler(0, 0, 0);
                quai.SetActive(true);
                thuoc_Tinh.death = false;
                thuoc_Tinh.hp_hientai = thuoc_Tinh.hp_toida;
                time_hoi_sinh_ht = time_hoi_sinh_bd;
            }    

        }
        if(chase.player.death&&!kich_hoat)
        {
            thuoc_Tinh.reset_stat();
            quai.transform.localPosition = new Vector3(0, 0, 0);
            quai.transform.localRotation = Quaternion.Euler(0, 0, 0);
            quai.SetActive(true);
            thuoc_Tinh.death = false;
            thuoc_Tinh.hp_hientai = thuoc_Tinh.hp_toida;
            time_hoi_sinh_ht = time_hoi_sinh_bd;
            kich_hoat = true;
            solan += 1;
        }
        if(main.hoisinh)
        {
            kich_hoat = false;
        }

    }
}
