using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MotorDeCreacion : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public void VolverInicio()
    {
        SceneManager.LoadSceneAsync(0);
    }
}
