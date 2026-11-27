using TMPro;
using UnityEngine;

public class hien_lv_dame : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public lv_main lv;
    public TextMeshProUGUI text;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        text.SetText("LEVEL:" + lv.lv_hientai + "                                                 " + "DAME:" + lv.thuoc_Tinh.dame_vatly + "           " + "EXP:"+lv.exp_gain+"/"+lv.lv_tieptheo);
    }
}
