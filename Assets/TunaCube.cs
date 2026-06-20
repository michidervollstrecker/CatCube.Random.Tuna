using System.Diagnostics;
using UnityEngine;

public class TunaCube : MonoBehaviour
{
    Stopwatch _timer = new Stopwatch();
    void LateUpdate()
    {
        System.Random _rnd = new System.Random();

        CRandom _crandom = new CRandom();
        _timer.Start();
        GameObject[] _tunacube = GameObject.FindGameObjectsWithTag("Tunacube");

        if (_tunacube[0].transform.position.y < -2)
        {
            _tunacube[0].transform.position = new Vector3(0, _crandom.get_r(_rnd.Next(2, 4)), 0);
            _tunacube[0].GetComponent<Rigidbody>().AddForce(_crandom.get_r(_rnd.Next(0, 4)), _crandom.get_r(_rnd.Next(0, 3)), _crandom.get_r(_rnd.Next(0, 4)), ForceMode.Impulse);
        }
        if (_tunacube[0].transform.position.y > 10)
        {
            _tunacube[0].transform.position = new Vector3(0, _crandom.get_r(_rnd.Next(2, 4)), 0);
        }
        if (_timer.ElapsedMilliseconds > 2000)
        {
            _tunacube[0].GetComponent<Rigidbody>().AddForce(0, -6, 0);
            _timer.Restart();
        }
    }

}

class CRandom
{
    internal int get_r(int _r)
    {
        return _r;
    }
}
