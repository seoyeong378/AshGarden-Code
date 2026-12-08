using UnityEngine;

public class UI_Billboard: MonoBehaviour
{
      Transform cam;

    void Start()
    {
        cam = Camera.main.transform;
    }
    private void LateUpdate()
    {

        transform.rotation = Quaternion.LookRotation(transform.position - cam.position);

    }
}
