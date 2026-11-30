using UnityEngine;

// gera uma estrutura arbórea 3D através da reescrita recursiva de uma cadeia de carateres
// e interpreta os comandos de movimento, rotação e pilha de estados ('[' e ']')
public class Plant : MonoBehaviour
{
	[Header("Parâmetros do L-System")]
    [Tooltip("Número de iterações (gerações) em que as regras de reescrita são aplicadas ao axioma.")]
    [SerializeField] private int age = 5;

    [Tooltip("Ângulo de rotação (em graus) aplicado pelos símbolos '+' e '-' em torno do eixo Z.")]
    [SerializeField] private float delta = 30f;

    [Tooltip("Comprimento do deslocamento vertical entre segmentos consecutivos.")]
    [SerializeField] private float distance = 1f;

    [Tooltip("Prefab utilizado para instanciar cada segmento ('F') da estrutura.")]
    [SerializeField] private GameObject treeTrunk;


    void Start()
    {
		// cria uma cápsula base na origem do objeto para marcar o ponto de partida do caule
    	GameObject stem = GameObject.CreatePrimitive (PrimitiveType.Capsule);
    	stem.transform.parent = this.transform;
    	stem.transform.localPosition = Vector3.zero;

		// gera a palavra final após 'age' derivações a partir do axioma "F" e interpreta em 3D
        string finalWord = this.rewrite("F", this.age);
        this.loop(finalWord, this.transform, true, 0, new State());
    }

   // Update is called once per frame
    void Update()
    {
        
    }

	// aplica recursivamente a regra de produção estocástica/determinística (F -> [+F]F[-F]F)
    // durante 'n' gerações e devolve a palavra resultante
    private string rewrite (string current, int n)
    {	

	  // caso base: quando não restam iterações, devolve a palavra acumulada
    	if (n <= 0) {
        	return current;
    	}
    	else {
        	string result = "";
        	foreach (char c in current) 
			{
				// substitui cada 'F' pelo sucessor e continua a derivar até atingir n = 0
            	if (c == 'F')
					result += rewrite ("[+F]F[-F]F", n - 1);
				else
					result += c; // mantém os restantes símbolos ('+', '-', '[', ']') inalterados
        	}
        return result;
        }
    }

	// percorre a palavra gerada e interpreta cada símbolo geometricamente (tartaruga 3D)
    // utiliza chamadas recursivas para simular a pilha de estados nos parênteses '[' e ']'
	private int loop (string word, Transform transform, bool firstPrefab, int from, State state)
	{
		int i = from;
		while (i < word.Length) {
			char ch = word[i];
			switch (ch) {
			case 'f':
				// avança a distância configurada sem instanciar geometria
				state.translation += this.distance;
				break;
			case '+':
				// roda positivamente (sentido anti-horário) em torno do eixo Z
				state.angleZ += this.delta;
				break;
			case '-':
				// roda negativamente (sentido horário) em torno do eixo Z
				state.angleZ -= this.delta;
				break;
			case '[':
				// início de ramo: guarda uma cópia do estado atual e delega a interpretação do sub-ramo
				i = this.loop (word, transform, firstPrefab, i + 1, new State (state));
				break;
			case ']':
				// fim de ramo: devolve o índice atual para retomar o contexto do ramo pai
				return i;
			case 'F':
				// instancia um novo segmento como filho do segmento anterior na hierarquia
				GameObject go = Instantiate (this.treeTrunk);
				go.transform.parent = transform;

				if (firstPrefab) {
					firstPrefab = false;
					go.transform.localPosition = UnityEngine.Vector3.zero;
				}
				else {
					go.transform.localPosition = new UnityEngine.Vector3 (0, this.distance, 0);
				}

				// aplica a inclinação acumulada e atualiza o referencial pai para os próximos segmentos
				go.transform.localRotation = UnityEngine.Quaternion.Euler (0, 0, state.angleZ);
				transform = go.transform;
				state.reset ();
				break;
			}
			i++;
		}
		return word.Length;
	}

}

// representa o estado local da tartaruga (ângulo em Z e translação acumulada)
// para permitir a clonagem e restauração de contexto nas ramificações
public class State
{
	public float angleZ = 0;
	public float translation = 0;

	public State () { }

	// construtor de cópia usado ao entrar num novo ramo '['
	public State (State s)
	{
		this.angleZ = s.angleZ;
		this.translation = s.translation;
	}

	// repõe o ângulo relativo após posicionar um segmento
	public void reset ()
	{
		this.angleZ = 0;
	}
}
