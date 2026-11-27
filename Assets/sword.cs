using UnityEngine;

public class sword : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public GameObject player;
    public thuoc_tinh thuoc_Tinh;
    public sword_attack sword_attack;
    public float daylui;
    void Start()
    {
        player = GameObject.FindWithTag("Player");
        thuoc_Tinh = player.GetComponent<thuoc_tinh>();
        sword_attack = player.GetComponent<sword_attack>();
    }

    // Update is called once per frame
    void Update()
    {

    }
}
