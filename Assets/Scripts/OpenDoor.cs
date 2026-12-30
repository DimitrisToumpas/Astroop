using System;
using System.Collections;
using UnityEngine;

public class OpenDoor : MonoBehaviour
{
    [SerializeField] AudioSource audioSource;

    private Transform doorLeft;
    private Transform doorRight;

    [Header("Settings")]
    [SerializeField] private float openDistance = 1.5f;
    [SerializeField] private float openSpeed = 2f;

    private Vector3 leftClosedPosition;
    private Vector3 rightClosedPosition;

    private bool isOpen = false;
    //private Coroutine doorCoroutine;

    private void Awake()
    {
        doorLeft = transform.Find("door left");
        doorRight = transform.Find("door right");

        if (doorLeft == null || doorRight == null)
        {
            Debug.LogError("DoorLeft or DoorRight not found!", this);
        }
    }

    void Start()
    {
        // Store the initial closed positions of the doors
        leftClosedPosition = doorLeft.transform.localPosition;
        rightClosedPosition = doorRight.transform.localPosition;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && !isOpen)
        {
            //Debug.Log("Player entered the trigger area.");
            // Open the doors when the player enters the trigger area
            isOpen = true;
            StartCoroutine(OpenDoors());
        }
    }

    //private void OnTriggerExit(Collider other)
    //{
    //    if (other.CompareTag("Player") && isOpen)
    //    {
    //        //Debug.Log("Player exited the trigger area.");
    //        // Close the doors when the player exits the trigger area
    //        doorLeft.transform.localPosition = leftClosedPosition;
    //        doorRight.transform.localPosition = rightClosedPosition;
    //    }
    //}

    private IEnumerator OpenDoors()
    {
        Vector3 leftTarget = leftClosedPosition + Vector3.right * openDistance;
        Vector3 rightTarget = rightClosedPosition + Vector3.left * openDistance;

        //Debug.Log($"Door sound: {audioSource}, clip: {audioSource.clip}, enabled: {audioSource.enabled}");
        audioSource.Play();

        float t = 0f;

        while (t < 1f)
        {
            t += Time.deltaTime * openSpeed;

            doorLeft.transform.localPosition = Vector3.Lerp(
                leftClosedPosition, leftTarget, t);

            doorRight.transform.localPosition = Vector3.Lerp(
                rightClosedPosition, rightTarget, t);

            yield return null;
        }
    }
}
