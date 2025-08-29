using UnityEngine;
using System.Collections.Generic;

public class Ecosistema : MonoBehaviour
{
    public int initialConejos = 5;
    public int initialZorros = 1;
    public int actualConejos;
    public int actualZorros;
    public int cazeria = 2;

    private float timer = 0;
    private int iteration = 0;
    public float secondsPerIteration = 1f;

    public GameObject conejosPrefab;
    public GameObject zorrosPrefab;
    public Transform praderaArea;
    public List<GameObject> conejosObjects = new List<GameObject>();
    public List<GameObject> zorroObjects = new List<GameObject>();
    void Start()
    {
        actualConejos = initialConejos;
        actualZorros = initialZorros;
        DrawPradera();
    }

    
    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= secondsPerIteration)
        {
            timer = 0;
            Simulate();
        }
    }

    void Simulate()
    {
        if (actualConejos <= 0) {
            actualZorros = 0;
            return;
                }
        

        iteration++;

        actualConejos = Mathf.Max(0,actualConejos + 5 - (cazeria * actualZorros));

        Debug.Log("Iteracion " +  iteration + ": " + actualConejos + " Conejos y " + actualZorros + " Zorros");

        ClearPradera();
        DrawPradera();

        if (actualConejos <= 0)
        {
            Debug.Log("Ya no hay conejos para cazar");
        }
    }

    void DrawPradera()
    {
        for (int i = 0; i < actualConejos; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-praderaArea.localScale.x / 2f, praderaArea.localScale.x / 2f),
                Random.Range(-praderaArea.localScale.y / 2f, praderaArea.localScale.y / 2f),
                0);

            Vector3 worldPos = praderaArea.position + randomPos;

            GameObject conejo = Instantiate(conejosPrefab, worldPos, Quaternion.identity);
            conejosObjects.Add(conejo);
        }

        for (int i = 0; i < actualZorros; i++)
        {
            Vector3 randomPos = new Vector3(
                Random.Range(-praderaArea.localScale.x / 2f, praderaArea.localScale.x / 2f),
                Random.Range(-praderaArea.localScale.y / 2f, praderaArea.localScale.y / 2f),
                0);

            Vector3 worldPos = praderaArea.position + randomPos;

            GameObject zorro = Instantiate(zorrosPrefab, worldPos, Quaternion.identity);
            zorroObjects.Add(zorro);
        }
    }

    void ClearPradera()
    {
        foreach (GameObject conejo in conejosObjects)
        {
            Destroy(conejo);
        }
        foreach (GameObject zorro in zorroObjects)
        {
            Destroy(zorro);
        }

        conejosObjects.Clear();
        zorroObjects.Clear();
    }
}
