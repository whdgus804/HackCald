using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AimUI : MonoBehaviour
{
    [SerializeField] float speed=3f;
    private void Update()
    {
        transform.Rotate(Vector3.forward * speed * Time.deltaTime, Space.Self);
    }
}
