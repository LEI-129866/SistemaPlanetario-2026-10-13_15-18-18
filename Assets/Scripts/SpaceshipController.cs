using UnityEngine;
using UnityEngine.InputSystem;

// controla o voo da nave espacial e calcula a atração gravitacional newtoniana
// exercida por todos os corpos celestes com massa (CelestialBody) presentes na cena
public class SpaceshipController : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private LSystemTester lSystemTester;
    [SerializeField] private CameraManager camManager;

    [Header("Configuração de Voo e Posição Inicial")]
    [SerializeField] private Vector3 initialPosition = new Vector3(0f, 10f, -40f);
    [SerializeField] private float thrustForce = 50f; // força base dos propulsores (em Newtons)
    [SerializeField] private float drag = 1.5f; // decaimento da velocidade quando não há propulsão
    [SerializeField] private float rotationSpeed = 90f; // velocidade angular de rotação da nave (em graus/s)
    [SerializeField] private float minGravityDistance = 2f; // distância mínima de segurança para evitar forças infinitas

    private Vector3 velocity = Vector3.zero;
    private Vector3 lastGravityForce = Vector3.zero;

    // propriedades públicas para leitura da velocidade e força gravitacional atual (útil para UI ou debug)
    public Vector3 Velocity => velocity;
    public Vector3 LastGravityForce => lastGravityForce;

    void Start()
    {
        // procura automaticamente o LSystemTester na cena caso não tenha sido atribuído no Inspector
        if (lSystemTester == null)
            lSystemTester = FindAnyObjectByType<LSystemTester>();

        ResetShip();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // tecla R repõe a nave na posição inicial com velocidade nula
        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            ResetShip();
        }

        // atualiza a orientação da nave em função dos comandos de rotação do teclado
        if (camManager != null && camManager.IsFollowingSpaceship) { HandleRotation(); }
    }

    // usa FixedUpdate para garantir passos de integração física constantes (independentes do FPS)
    void FixedUpdate()
    {
        float G = 6.6743e-11f;
        float shipMass = 1000f;

        // obtém a constante gravitacional (G) e a massa da nave lidas do ficheiro de configuração
        if (lSystemTester != null && lSystemTester.Config != null)
        {
            G = lSystemTester.Config.gravitationalConstant;
            shipMass = Mathf.Max(0.001f, lSystemTester.Config.spaceshipMass); // Evita divisão por zero
        }

        // calcula a resultante das forças gravitacionais exercidas pela estrela, planetas e luas
        Vector3 totalGravityForce = ComputeGravitationalForce(G, shipMass);
        lastGravityForce = totalGravityForce;

        // calcula a força de propulsão aplicada pelo jogador
        Vector3 thrust = Vector3.zero;

        if (camManager != null && camManager.isFollowingSpaceShip()) { thrust = ComputeThrustForce(); }

        // Segunda Lei de Newton (a = F_resultante / m) e integração de Euler para velocidade e posição
        Vector3 acceleration = (totalGravityForce + thrust) / shipMass;
        velocity += acceleration * Time.fixedDeltaTime;

        // Faz a velocidade decair quando o jogador solta o botão ou quando a força é menor
        if (drag > 0f)
        {
            velocity *= Mathf.Exp(-drag * Time.fixedDeltaTime);
        }

        transform.position += velocity * Time.fixedDeltaTime;
    }

    // aplica a Lei da Atração Universal de Newton: F = G * (M * m) / r^2 para cada astro da cena
    private Vector3 ComputeGravitationalForce(float G, float shipMass)
    {
        Vector3 netForce = Vector3.zero;
        CelestialBody[] bodies = FindObjectsByType<CelestialBody>();

        foreach (CelestialBody body in bodies)
        {
            // ignora objetos sem massa (como anéis ou nuvens de gás)
            if (body == null || body.Mass <= 0f) continue;

            // vetor que aponta da nave para o centro do astro
            Vector3 direction = body.transform.position - transform.position;
            float distance = direction.magnitude;

            if (distance < 0.0001f) continue;

            // limita a distância mínima ao raio de segurança para evitar forças infinitas perto do centro do astro
            float clampedDist = Mathf.Max(distance, minGravityDistance);
            float forceMagnitude = G * (body.Mass * shipMass) / (clampedDist * clampedDist);

            // soma a contribuição vetorial deste astro à força gravitacional total
            netForce += direction.normalized * forceMagnitude;
        }

        return netForce;
    }

    // lê os comandos de aceleração frontal (Space) e o turbo (Left Shift)
    private Vector3 ComputeThrustForce()
    {
        if (Keyboard.current == null) return Vector3.zero;

        float forwardInput = 0f;
        if (Keyboard.current.spaceKey.isPressed) forwardInput += 1f;

        // triplica a potência dos propulsores enquanto Left Shift estiver pressionado
        float boost = Keyboard.current.leftShiftKey.isPressed ? 3f : 1f;

        return transform.forward * (forwardInput * thrustForce * boost);
    }

    // lê os comandos de orientação da nave nos 3 eixos locais (guinada, arfagem e rolamento)
    private void HandleRotation()
    {
        float vYaw = 0f;   // A / D
        float hYaw = 0f;   // W / S
        float roll = 0f;   // Q / E

        if (Keyboard.current.wKey.isPressed) hYaw -= 1f;
        if (Keyboard.current.aKey.isPressed) vYaw -= 1f;
        if (Keyboard.current.sKey.isPressed) hYaw += 1f;
        if (Keyboard.current.dKey.isPressed) vYaw += 1f;

        if (Keyboard.current.qKey.isPressed) roll += 1f;
        if (Keyboard.current.eKey.isPressed) roll -= 1f;

        // aplica a rotação incremental no referencial local da própria nave
        Vector3 eulerDelta = new Vector3(hYaw, vYaw, roll) * (rotationSpeed * Time.deltaTime);
        transform.Rotate(eulerDelta, Space.Self);
    }

    // repõe a nave na posição e orientação iniciais, anulando a velocidade acumulada
    public void ResetShip()
    {
        transform.position = initialPosition;
        transform.rotation = Quaternion.identity;
        velocity = Vector3.zero;
        lastGravityForce = Vector3.zero;
    }
}