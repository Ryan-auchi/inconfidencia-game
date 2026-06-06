using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public GameObject cameraGuerreiro;
    public GameObject cameraBatedor;
    public GameObject cameraXama;

    public void MostrarCamera(int indice)
    {
        cameraGuerreiro.SetActive(false);
        cameraBatedor.SetActive(false);
        cameraXama.SetActive(false);

        switch (indice)
        {
            case 0:
                cameraGuerreiro.SetActive(true);
                break;

            case 1:
                cameraBatedor.SetActive(true);
                break;

            case 2:
                cameraXama.SetActive(true);
                break;
        }
    }
}