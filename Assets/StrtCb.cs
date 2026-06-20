using NUnit.Framework.Internal;
using System.Diagnostics;
using UnityEngine;

public class StrtCb : MonoBehaviour
{
    AudioSource _mAudioSource;
    internal float _ic = 0.0f;
    private Renderer _Re1;
    internal GameObject[] _ga1;
    internal int _index;
    internal int _x = 0;
    Stopwatch _timer = new Stopwatch();
    Randomizer _rnd = Randomizer.CreateRandomizer();
    private void Awake()
    {
        GameObject[] _ga1 = GameObject.FindGameObjectsWithTag("Stcube");
        _index = _ga1.Length;
        UnityEngine.Debug.Log("Index_Stcube  " + _index);

        for (int _in = 0; _in <= _index - 1; _in++)
        {
            _ga1[_in].GetComponent<Renderer>().material.color = Color.Lerp(Color.grey, Color.red, _ic);
        }
    }
    private void Start()
    {
        _mAudioSource = GetComponent<AudioSource>();

    }

    private void LateUpdate()
    {
        GameObject[] _ga0 = GameObject.FindGameObjectsWithTag("Stcube");

        if (Input.GetMouseButtonDown(0))
        {
            if (_ic < 1.0 && _ic > -0.1)
            {
                _ic = _ic + 0.1f;
            }
            for (_x = 0; _x < _index; _x++)
            {
                _ga0[_x].GetComponent<Renderer>().material.color = Color.Lerp(Color.grey, Color.red, _ic);

            }
        }
        if (Input.GetMouseButtonDown(1))
        {
            if (_ic > -0.0 && _ic < 1.1)
            {
                _ic = _ic - 0.1f;
                UnityEngine.Debug.Log(_ic);
            }
            for (_x = 0; _x < _index; _x++)
            {
                _ga0[_x].GetComponent<Renderer>().material.color = Color.Lerp(Color.grey, Color.red, _ic);
            }

        }
    }


    private void OnCollisionStay(Collision collision)
    {
        _timer.Start();
        Color _grndcolor = GetComponent<Renderer>().material.color;
        if (_timer.ElapsedMilliseconds > 300)
        {
            collision.collider.GetComponent<Renderer>().material.color = Color.Lerp(Color.grey, Color.red, _ic + (float)0.1);
        }
        if (_timer.ElapsedMilliseconds > 800)
        {
            collision.collider.GetComponent<Renderer>().material.color = Color.Lerp(Color.grey, Color.red, _ic + (float)0.2);
        }
        if (_timer.ElapsedMilliseconds > 1500)
        {
            collision.collider.GetComponent<Renderer>().material.color = Color.Lerp(Color.grey, Color.red, _ic + (float)0.3);
        }
        if (_timer.ElapsedMilliseconds > 2000)
        {
            collision.collider.GetComponent<Renderer>().material.color = Color.Lerp(Color.grey, Color.red, _ic + (float)0.4);
        }

        if (_timer.ElapsedMilliseconds > 3000)
        {

            collision.collider.GetComponent<Renderer>().material.color = Color.Lerp(Color.grey, Color.darkRed, _ic + (float)0.6);

            if (_timer.ElapsedMilliseconds > 3100)
            {
                _timer.Restart();
            }
        }
    }

}

