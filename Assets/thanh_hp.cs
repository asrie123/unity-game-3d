using JetBrains.Annotations;
using UnityEngine;

public class thanh_hp : MonoBehaviour
{
    public thuoc_tinh thuoc_Tinh;
    public float phan_tram_khoang_tru;
    public float khoang_tru;
    public RectTransform trans;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameObject player = GameObject.FindWithTag("Player");
        thuoc_Tinh = player.GetComponent<thuoc_tinh>();
    }

    // Update is called once per frame
    void Update()
    {
        if (thuoc_Tinh.hp_hien_tai < thuoc_Tinh.hp_toi_da)
        {
            phan_tram_khoang_tru = (thuoc_Tinh.hp_hien_tai - thuoc_Tinh.hp_toi_da) / thuoc_Tinh.hp_toi_da;
            khoang_tru = trans.sizeDelta.x * phan_tram_khoang_tru * 0.5f;
            
        }
        else
        {
            khoang_tru = 0;
        }
        if(khoang_tru<=-100f)
        {
            khoang_tru = -100f;
        }
        trans.localPosition = new Vector3(khoang_tru, trans.localPosition.y, trans.localPosition.z);
        trans.localScale = new Vector3((thuoc_Tinh.hp_hien_tai / thuoc_Tinh.hp_toi_da), trans.localScale.y, trans.localScale.z);


    }
}
