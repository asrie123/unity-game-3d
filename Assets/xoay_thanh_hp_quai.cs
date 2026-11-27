using UnityEngine;

public class xoay_thanh_hp_quai : MonoBehaviour
{
    public RectTransform canvas;
    public Transform quai;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void FixedUpdate()
    {
        canvas.rotation = Quaternion.Euler(0, -quai.rotation.y, 0);
    }
}
