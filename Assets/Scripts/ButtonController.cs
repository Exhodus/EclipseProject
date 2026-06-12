using System;
using System.Collections;
using UnityEngine;

public class ButtonController : MonoBehaviour
{
    private Rigidbody _rb;
    private bool down = false;
    [SerializeField] private float _moveVelocity;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }

    private void OnCollisionEnter(Collision collision)
    {
        PickUp pickup;
        if (collision.gameObject.TryGetComponent<PickUp>(out pickup))
        {
            StartCoroutine(MoveDown());
        }

    }

    private IEnumerator MoveDown()
    {
        while (transform.position.y > 0.25f)
        {
            yield return new WaitForEndOfFrame();
            _rb.linearVelocity = new Vector3(0, -0.2f, 0) * _moveVelocity;
        }
        _rb.linearVelocity = Vector3.zero;
        down = true;
    }


    private void OnCollisionExit(Collision collision)
    {
         if (down)
        {
            StartCoroutine(MoveUp());
        }
    }
    private IEnumerator MoveUp()
    {
        while (transform.position.y < 0.4f)
        {
            yield return new WaitForEndOfFrame();
            _rb.linearVelocity = new Vector3(0, -0.2f, 0) * _moveVelocity;
        }
        _rb.linearVelocity = Vector3.zero;
        down = false;
    }
}
