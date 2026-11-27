using TMPro;
using UnityEngine;

public class thong_bao_chet : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject bang;
    public TextMeshProUGUI text;
    public thuoc_tinh thuoc_Tinh;
    public RESPAWN_MAIN respawn;
    void Start()
    {
    }

    // Update is called once per frame
    void Update()
    {
        if(thuoc_Tinh.death)
        {
            bang.SetActive(true);
            text.SetText("            Ban da chet" + "\n"+"\n" + "         hoi sinh sau " + Mathf.RoundToInt(respawn.time_hoi_sinh_ht)+"s");
        }
        else
        {
            bang.SetActive(false);
        }    
    }
}
