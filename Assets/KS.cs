using System;
using System.Collections;
using UnityEngine;

public class KS : MonoBehaviour
{
    [Range(0, 255)]
    [SerializeField] public float _er = 155;
    [Range(0, 255)]
    [SerializeField] public float _eg = 0;
    [Range(0, 255)]
    [SerializeField] public float _eb = 0;
    [Range(0, 255)]
    [SerializeField] public float _ea = 255;

    [Range(0, 1)]
    public float _changeval = 0f;



    void LateUpdate()
    {
        Color _startcolor = new Color(_er, _eg, _eb, _ea);




        if (Input.GetMouseButtonDown(0))

        {
            _changeval = _changeval + 0.1f;
            Vector3 _mousepos = Input.mousePosition;
            Ray _ray = Camera.main.ScreenPointToRay(_mousepos);
            Physics.Raycast(_ray, out RaycastHit _hit);
            if (_hit.collider.tag == "Stcube")
            {
                {

                    GetComponentInChildren<Renderer>().material.color = Color.red;
                    Debug.Log("");

                }
                if (_changeval >= 1)
                {
                    Debug.Log("Return");
                    return;
                }



            }
        }
    }

    IEnumerator EWait()
    {
        Debug.Log("Ewait");
        _changeval = _changeval + 0.1f;
        yield return new WaitForSeconds(1f);

    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Stcube")

            Debug.Log("StCube_triggerenter ");
        other.GetComponentInChildren<Renderer>().material.color = Color.red;




    }
}








//Color32 RGBA


