using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Valve;
using Valve.VR;
using Valve.VR.InteractionSystem;


public class Grabbing : MonoBehaviour

{

    GameObject thingBeingGrabbed;
    public Vector3 velocityObject;
    public Vector3 angularVelocityObject;

    public SphereCollider Circle;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
        if (SteamVR_Input.GetStateDown("GrabPinch", SteamVR_Input_Sources.Any))
        {
            if (thingBeingGrabbed != null)
            {
                // set the game object that the script is on as the parent of another object
                thingBeingGrabbed.transform.parent = transform;
                thingBeingGrabbed.transform.localPosition = Vector3.zero;
                thingBeingGrabbed.GetComponent<Rigidbody>().isKinematic = true;
                Circle.enabled = false;

                Hand h = GetComponent<Hand>();
                Rigidbody toThrow = thingBeingGrabbed.GetComponent<Rigidbody>();
                toThrow.velocity = h.trackedObject.GetVelocity();
                velocityObject = toThrow.velocity;
                toThrow.angularVelocity = h.trackedObject.GetAngularVelocity();
                angularVelocityObject = toThrow.angularVelocity;
            }
           


        }
        if (SteamVR_Input.GetStateUp("GrabPinch", SteamVR_Input_Sources.Any))
        {
            thingBeingGrabbed.transform.parent = null;
            thingBeingGrabbed.GetComponent<Rigidbody>().velocity = velocityObject;
            Console.WriteLine(thingBeingGrabbed.GetComponent<Rigidbody>().velocity);
            thingBeingGrabbed.GetComponent<Rigidbody>().angularVelocity = angularVelocityObject;
            thingBeingGrabbed.GetComponent<Rigidbody>().isKinematic = false;
            Circle.enabled = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        thingBeingGrabbed = other.gameObject;
    }

    private void OnTriggerExit(Collider other)
    {
        Console.WriteLine("Nothing");
        thingBeingGrabbed = null;
        
    }
}
