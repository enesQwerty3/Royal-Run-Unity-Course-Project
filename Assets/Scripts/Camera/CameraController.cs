using UnityEngine;
using Unity.Cinemachine;
using System.Collections;

public class CameraController : MonoBehaviour
{
    [SerializeField] float minFov = 90f;
    [SerializeField] float maxFov = 120f;
    [SerializeField] float zoomDuration = 1f;
    [SerializeField] float zoomSpeed = 5f;
    [SerializeField] ParticleSystem SpeedUpParticleSystem;
    CinemachineCamera cineMachineCamera;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        cineMachineCamera = GetComponent<CinemachineCamera>();
    }

    public void ChangeCameraFov(float speedAmount)
    {
        StopAllCoroutines();
        StartCoroutine(ChangeFOVRoutine(speedAmount));
        
        if(speedAmount > 0)
        {
            SpeedUpParticleSystem.Play();
        }
    }

    IEnumerator ChangeFOVRoutine(float speedAmount)
    {
        float StartFov = cineMachineCamera.Lens.FieldOfView;
        float targetFov = Mathf.Clamp(StartFov + speedAmount * zoomSpeed, minFov, maxFov);

        float elpasedTime = 0f;
        while (elpasedTime < zoomDuration)
        {
            elpasedTime += Time.deltaTime;
            cineMachineCamera.Lens.FieldOfView = Mathf.Lerp(StartFov, targetFov, elpasedTime / zoomDuration);
            yield return null;
        }

    }
}
