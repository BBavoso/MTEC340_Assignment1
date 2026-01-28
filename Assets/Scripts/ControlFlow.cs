using UnityEngine;

public class ControlFlow : MonoBehaviour {
    public bool flag;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log($"Boolean flag {(flag ? "is" : "isn't")} set");

        int powersToPrint = 10;
        for (int i = 1; i <= powersToPrint; i++) {
            Debug.Log($"The {i} power of 2 is {Mathf.Pow(2, i)}");
        }
    }
}
