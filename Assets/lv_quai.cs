using UnityEngine;

public class lv_quai : MonoBehaviour
{
    public int lv;
    public float exp;
    public lv_main lv_main;
    public bool gain;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
       
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void tang_exp()
    {
        lv_main.huy_thoigian = 1;
        lv_main.gain_exp = true;
        lv_main.exp_gain += exp;
    }
}
