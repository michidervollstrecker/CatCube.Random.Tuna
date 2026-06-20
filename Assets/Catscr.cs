using NUnit.Framework.Internal;
using UnityEngine;

public class Catscr : MonoBehaviour
{
    AudioSource _mAudioSource;
    Randomizer _rnd = Randomizer.CreateRandomizer();
    CRandom _crandom = new CRandom();
    int _cnt = 1;


    void LateUpdate()
    {
        GameObject[] _cat = GameObject.FindGameObjectsWithTag("Catcube");
        Camera.main.transform.LookAt(_cat[0].transform.position);
        if (_cat[0].transform.position.y < -1)
        {
            _cat[0].transform.position = new Vector3(0, 4, 0);
            _cnt--;
        }
        if (_cat[0].transform.position.y > 5)
        {
            _cat[0].transform.position = new Vector3(0, 4, 0);
        }
        if (_cnt >= 5)
        {
            _cat[0].GetComponent<Renderer>().material.color = Color.white;

        }
        if (_cnt <= 0)
        {
            _cat[0].GetComponent<Renderer>().material.color = Color.black;
        }




        if (Input.GetKey(KeyCode.W))
        {
            _cat[0].GetComponent<Rigidbody>().AddForce(Vector3.back * 15);
        }
        if (Input.GetKey(KeyCode.A))
        {
            _cat[0].GetComponent<Rigidbody>().AddForce(Vector3.right * 15);
        }
        if (Input.GetKey(KeyCode.S))
        {
            _cat[0].GetComponent<Rigidbody>().AddForce(Vector3.forward * 15);
        }
        if (Input.GetKey(KeyCode.D))
        {
            _cat[0].GetComponent<Rigidbody>().AddForce(Vector3.left * 15);
        }
        if (_cnt < 0)
        {
            _cat[0].GetComponent<Renderer>().material.color = Color.black;
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Tunacube")
        {
            GetComponent<AudioSource>().Play();
            GetComponent<Rigidbody>().useGravity = false;
            UnityEngine.Debug.Log("Count " + _cnt);

            collision.collider.GetComponent<Rigidbody>().AddForce(_crandom.get_r(_rnd.Next(0, 40)), _crandom.get_r(_rnd.Next(0, 2)), _crandom.get_r(_rnd.Next(0, 40)));
            if (_cnt >= 5)
            {

            }
            _cnt++;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        GetComponent<Rigidbody>().useGravity = true;
    }
    class CRandom
    {
        internal int get_r(int _r)
        {
            return _r;
        }
    }
}
