using Unity.Jobs;
using Unity.VisualScripting;
using UnityEngine;

public class di_chuyen : MonoBehaviour
{
    public thuoc_tinh thuoc_Tinh;
    public Rigidbody rb;
    public BoxCollider box;
    public bool tha_phim;
    public Animation anim;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!thuoc_Tinh.cam_di_chuyen)
        {
            if (Input.GetKey(KeyCode.D))
            {
                rb.linearVelocity = new Vector3(thuoc_Tinh.tocdo, 0, 0);
                rb.transform.localRotation = Quaternion.Euler(0, 90, 0);
                thuoc_Tinh.dang_move = true;
            }
            else if (Input.GetKey(KeyCode.A))
            {
                rb.linearVelocity = new Vector3(-thuoc_Tinh.tocdo, 0, 0);
                rb.transform.localRotation = Quaternion.Euler(0, -90, 0);
                thuoc_Tinh.dang_move = true;
            }
            else if (Input.GetKey(KeyCode.S))
            {
                rb.linearVelocity = new Vector3(0, 0, -thuoc_Tinh.tocdo);
                rb.transform.localRotation = Quaternion.Euler(0, 180, 0);
                thuoc_Tinh.dang_move = true;
            }
            else if (Input.GetKey(KeyCode.W))
            {
                rb.linearVelocity = new Vector3(0, 0, thuoc_Tinh.tocdo);
                rb.transform.localRotation = Quaternion.Euler(0, 0, 0);
                thuoc_Tinh.dang_move = true;
            }
            else
            {
                thuoc_Tinh.dang_move = false;
                rb.linearVelocity = new Vector3(0, 0, 0);
            }
        }
    }
    bool check_tha_phim()
    {
        if (Input.GetKey(KeyCode.A))
        {
            return false;
        }    
        if (Input.GetKey(KeyCode.S))
        {
            return false;
        }    
        if (Input.GetKey(KeyCode.D))
        {
            return false;
        }
        if (Input.GetKey(KeyCode.W))
        {
            return false;
        }
        return true;
    }    
}
