using UnityEngine;

// controla a rotação própria de um astro em torno do seu eixo vertical local (eixo Y / vetor u da tartaruga)
public class SelfRotationScript : MonoBehaviour
{
    [SerializeField] private float rotationSpeed = 40.0f; // velocidade angular de rotação em graus por segundo

    void Update()
    {
        // aplica a rotação no referencial local do objeto, escalada pelo fator temporal global da simulação
        transform.Rotate(Vector3.up, rotationSpeed * OrbitParent.TimeScaleMultiplier * Time.deltaTime, Space.Self);
    }

    // define a velocidade de rotação (chamado pelo SceneBuilder após converter alpha de rad/s para graus/s)
    public void SetRotationSpeed(float degreesPerSecond)
    {
        rotationSpeed = degreesPerSecond;
    }
}

//void Start()
    //{
    //    
    //}
    //
    //void Update()
    //{
    //    transform.Rotate(Vector3.up, rotationSpeed * Time.deltaTime);
    //}