using UnityEngine;

public class thanh_hp_quai : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public thuoc_tinh_quai thuoc_Tinh;
    public float phan_tram_khoang_tru;
    public float khoang_tru;
    public RectTransform trans;
    public float vi_tri_mac_dinh;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (thuoc_Tinh.hp_hientai < thuoc_Tinh.hp_toida)
        {
            phan_tram_khoang_tru = (thuoc_Tinh.hp_hientai - thuoc_Tinh.hp_toida) / thuoc_Tinh.hp_toida;
            khoang_tru = trans.sizeDelta.x * phan_tram_khoang_tru * 0.5f;

        }
        else
        {
            khoang_tru = 0;
        }
        trans.localPosition = new Vector3(khoang_tru, trans.localPosition.y, trans.localPosition.z);
        trans.localScale = new Vector3((thuoc_Tinh.hp_hientai / thuoc_Tinh.hp_toida), trans.localScale.y, trans.localScale.z);
    }
}
