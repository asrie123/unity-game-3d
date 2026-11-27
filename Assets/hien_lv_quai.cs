using TMPro;
using UnityEngine;

public class hien_lv_quai : MonoBehaviour
{
    public thuoc_tinh_quai thuoc_Tinh;
    public TextMeshProUGUI text;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        text.SetText("LV." + thuoc_Tinh.lv.lv);
    }
}
