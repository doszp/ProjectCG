using UnityEngine;
using UnityEngine.SceneManagement;

public class TransicionarLvl : MonoBehaviour
{

    [SerializeField] string sceneName;

    private void OnTriggerEnter(Collider other)
    {     
        if (other.CompareTag("Player"))
        {
            // Transição para o próximo nível

            SceneManager.LoadScene(sceneName);

        }
    }
}
