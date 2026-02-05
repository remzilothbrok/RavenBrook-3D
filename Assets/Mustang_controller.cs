using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Jeep_Controller : MonoBehaviour
{
    private const string HORIZONTAL = "Horizontal";
    private const string VERTICAL = "Vertical";

    private float horizontalInput;
    private float verticalInput;
    private float currentSteerAngle;
    private float currentbrakeForce;
    private bool isBreaking;

    [SerializeField] private float motorForce;
    [SerializeField] private float brakeForce;
    [SerializeField] private float maxSteerAngle;

    [SerializeField] private WheelCollider fl_WheelCollider;
    [SerializeField] private WheelCollider fr_WheelCollider;
    [SerializeField] private WheelCollider rl_WheelCollider;
    [SerializeField] private WheelCollider rr_WheelCollider;

    [SerializeField] private Transform fl_WheelTransform;
    [SerializeField] private Transform fr_WheelTransform;
    [SerializeField] private Transform rl_WheelTransform;
    [SerializeField] private Transform rr_WheelTransform;


    private void FixedUpdate()
    {
        GetInput();
        HandleMotor();
        HandleSteering();
        UpdateWheels();
    }


    private void GetInput()
    {
        horizontalInput = Input.GetAxis(HORIZONTAL);
        verticalInput = Input.GetAxis(VERTICAL);
        isBreaking = Input.GetKey(KeyCode.Space);
    }


    private void HandleMotor()
    {
        fl_WheelCollider.motorTorque = verticalInput * motorForce;
        fr_WheelCollider.motorTorque = verticalInput * motorForce;
        currentbrakeForce = isBreaking ? brakeForce : 0f;
        ApplyBreaking();
    }


    private void ApplyBreaking()
    {
        fl_WheelCollider.brakeTorque = currentbrakeForce;
        fr_WheelCollider.brakeTorque = currentbrakeForce;
        rl_WheelCollider.brakeTorque = currentbrakeForce;
        rr_WheelCollider.brakeTorque = currentbrakeForce;
    }


    private void HandleSteering()
    {
        currentSteerAngle = maxSteerAngle * horizontalInput;
        fl_WheelCollider.steerAngle = currentSteerAngle;
        fr_WheelCollider.steerAngle = currentSteerAngle;
    }


    private void UpdateWheels()
    {
        UpdateSingleWheel(fl_WheelCollider, fl_WheelTransform);
        UpdateSingleWheel(fr_WheelCollider, fr_WheelTransform);
        UpdateSingleWheel(rl_WheelCollider, rl_WheelTransform);
        UpdateSingleWheel(rr_WheelCollider, rr_WheelTransform);
    }


    private void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        wheelTransform.position = pos;
        wheelTransform.rotation = rot;
    }
}
