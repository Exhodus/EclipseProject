using System;
using System.Collections;
using UnityEngine;

public class PickUp : MonoBehaviour, IInteract {

    private Rigidbody rb;
    [SerializeField] private Transform uipoint;
    [SerializeField] private float moveSpeed;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public bool Interact()
    {
        StartCoroutine(PlaceOnUI());

        return true;
    }

    public void Place(RaycastHit hit)
    {
        transform.SetParent(null);
        StartCoroutine (PlaceOnWorld(hit));
    }

    private IEnumerator PlaceOnWorld(RaycastHit hit)
    {
        float difference = Vector3.Distance(transform.position, hit.point);
        Vector3 direction = (hit.point - transform.position).normalized;
        Debug.Log(difference);

        while (difference > 0.5)
        {
            yield return new WaitForEndOfFrame();
            rb.linearVelocity = direction * moveSpeed;
            difference = Vector3.Distance(transform.position, hit.point);
        }
        rb.linearVelocity = Vector3.zero;
        rb.useGravity = true;
    }

    private IEnumerator PlaceOnUI()
    {
        float difference = Vector3.Distance(transform.position, uipoint.position);
        Vector3 direction;
        Vector3 lookDirection;
        Camera cam = Camera.main;

        while (difference > 0.1)
        {
            yield return new WaitForEndOfFrame();

            direction = (uipoint.position - transform.position).normalized;
            rb.linearVelocity = direction * moveSpeed;
            
            lookDirection = (cam.transform.position - transform.position).normalized;
            lookDirection.y = 0;
            transform.rotation = Quaternion.LookRotation(lookDirection);
            difference = Vector3.Distance(transform.position, uipoint.position);
        }
        rb.linearVelocity = Vector3.zero;
        rb.useGravity = false;
        transform.SetParent(uipoint);
    }
}
