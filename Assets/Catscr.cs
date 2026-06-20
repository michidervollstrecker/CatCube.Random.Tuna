using NUnit.Framework.Internal;
using UnityEngine;

public class Catscr : MonoBehaviour
{
    AudioSource _mAudioSource;
    Randomizer _rnd = Randomizer.CreateRandomizer();
    CRandom _crandom = new CRandom();
    int _cnt = 0;


    void LateUpdate()
    {
        GameObject[] _cat = GameObject.FindGameObjectsWithTag("Catcube");
        Camera.main.transform.LookAt(_cat[0].transform.position);
        if (_cat[0].transform.position.y < -1)
        {
            _cat[0].transform.position = new Vector3(0, 4, 0);
        }


        if (Input.GetKey(KeyCode.W))
        {
            _cat[0].GetComponent<Rigidbody>().AddForce(Vector3.back * 20);
        }
        if (Input.GetKey(KeyCode.A))
        {
            _cat[0].GetComponent<Rigidbody>().AddForce(Vector3.right * 20);
        }
        if (Input.GetKey(KeyCode.S))
        {
            _cat[0].GetComponent<Rigidbody>().AddForce(Vector3.forward * 20);
        }
        if (Input.GetKey(KeyCode.D))
        {
            _cat[0].GetComponent<Rigidbody>().AddForce(Vector3.left * 20);
        }
    }
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.tag == "Tunacube")
        {
            GetComponent<AudioSource>().Play();
            UnityEngine.Debug.Log("Count " + _cnt);

            collision.collider.GetComponent<Rigidbody>().AddForce(_crandom.get_r(_rnd.Next(0, 40)), _crandom.get_r(_rnd.Next(0, 2)), _crandom.get_r(_rnd.Next(0, 40)));
            _cnt++;
        }
    }
    class CRandom
    {
        internal int get_r(int _r)
        {
            return _r;
        }
    }
}
