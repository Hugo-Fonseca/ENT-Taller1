using UnityEngine;

public class AliensSimulation : MonoBehaviour
{
    public int initialHumans = 10;
    public int initialAliens = 10;
    public int actualHumans;
    public int actualAliens;
    public int abductionPerDay = 2;

    private float timer = 0;
    private int iteration = 0;
    public float secondsPerIteration = 1f;
    void Start()
    {
        actualAliens = initialAliens;
        actualHumans = initialHumans;

    }

    
    void Update()
    {
        if (timer >= secondsPerIteration)
        {
            timer = 0;
            Simulate();
        }
    }

    void Simulate()
    {
        if (actualHumans <= 0 || actualAliens <= 0) return;

        iteration++;

        actualHumans = actualHumans - (actualAliens * abductionPerDay);

        if (iteration % 3 == 0 && actualAliens > 0)
        {
            actualAliens--;
            Debug.Log("Alien muerto");
        }

        Debug.Log("Iteracion " +  iteration + ": " + actualHumans + " humanos y " + actualAliens + " aliens");

    }
}
