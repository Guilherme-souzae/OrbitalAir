using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class Manager : MonoBehaviour
{
    public static Manager Instance { get; private set; }

    public Transform rocketSpawn;
    public GameObject rocketPrefab;
    public float simulationTime = 10f;
    public int epochs = 100;
    public int populationSize = 100;
    public int elitesCount = 10;
    public float mutationRate = 0.1f;
    public float mutationStrength = 0.2f;

    private GameObject[] populationRockets;
    private RocketBrain[] populationBrains;
    private int currentEpoch = 0;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    private void Start()
    {
        populationRockets = new GameObject[populationSize];
        populationBrains = new RocketBrain[populationSize];

        for (int i = 0; i < populationSize; i++)
        {
            populationRockets[i] = Instantiate(rocketPrefab, rocketSpawn.position, Quaternion.identity);
            populationBrains[i] = populationRockets[i].GetComponent<RocketBrain>();
            populationBrains[i].brain = new NeuralNetwork();
            populationBrains[i].brain.Randomize();
        }

        InvokeRepeating(nameof(Evolve), simulationTime, simulationTime);
    }

    private void Evolve()
    {
        // 0. Verifica se atingiu o limite de épocas
        if (currentEpoch >= epochs)
        {
            HappyEnding();
            return;
        }

        else
        {
            currentEpoch++;
        }

        // 1. Pega os elites
        RocketBrain[] elites = GetElite();
        NeuralNetwork[] eliteBrains = elites.Select(e => e.brain).ToArray();

        // 1.1 Exibe os dados do melhor indivíduo
        var best = elites[0];
        best.ShowLogData();

        // 2. Gera nova população
        List<NeuralNetwork> newBrains = new List<NeuralNetwork>();

        // Elites sobrevivem intactos
        foreach (var elite in eliteBrains)
            newBrains.Add(elite.Clone());

        // Filhos de crossover entre elites
        int crossoverCount = populationSize / 5;
        for (int i = 0; i < crossoverCount; i++)
        {
            NeuralNetwork parentA = eliteBrains[Random.Range(0, elitesCount)];
            NeuralNetwork parentB = eliteBrains[Random.Range(0, elitesCount)];
            newBrains.Add(Crossover(parentA, parentB));
        }

        // Restante: mutações dos elites
        while (newBrains.Count < populationSize)
        {
            NeuralNetwork parent = eliteBrains[Random.Range(0, elitesCount)];
            newBrains.Add(Mutate(parent.Clone()));
        }

        // 3. Reseta e redistribui
        for (int i = 0; i < populationSize; i++)
        {
            populationRockets[i].transform.position = rocketSpawn.position;
            populationRockets[i].transform.rotation = Quaternion.identity;

            Rigidbody2D rb = populationRockets[i].GetComponent<Rigidbody2D>();
            rb.linearVelocity = Vector2.zero;
            rb.angularVelocity = 0f;

            populationBrains[i].brain = newBrains[i];
        }
    }

    private RocketBrain[] GetElite()
    {
        // Ordena decrescente por fitness (melhor primeiro)
        return populationBrains.OrderByDescending(b => b.GetFitness()).Take(elitesCount).ToArray();
    }

    private NeuralNetwork Crossover(NeuralNetwork parent1, NeuralNetwork parent2)
    {
        NeuralNetwork child = new NeuralNetwork();
        for (int i = 0; i < child.W1.GetLength(0); i++)
            for (int j = 0; j < child.W1.GetLength(1); j++)
                child.W1[i, j] = Random.value < 0.5f ? parent1.W1[i, j] : parent2.W1[i, j];
        for (int i = 0; i < child.W2.GetLength(0); i++)
            for (int j = 0; j < child.W2.GetLength(1); j++)
                child.W2[i, j] = Random.value < 0.5f ? parent1.W2[i, j] : parent2.W2[i, j];
        for (int i = 0; i < child.b1.Length; i++)
            child.b1[i] = Random.value < 0.5f ? parent1.b1[i] : parent2.b1[i];
        for (int i = 0; i < child.b2.Length; i++)
            child.b2[i] = Random.value < 0.5f ? parent1.b2[i] : parent2.b2[i];
        return child;
    }

    private NeuralNetwork Mutate(NeuralNetwork brain)
    {
        for (int i = 0; i < brain.W1.GetLength(0); i++)
            for (int j = 0; j < brain.W1.GetLength(1); j++)
                if (Random.value < mutationRate)
                    brain.W1[i, j] += GaussianNoise(mutationStrength);

        for (int i = 0; i < brain.W2.GetLength(0); i++)
            for (int j = 0; j < brain.W2.GetLength(1); j++)
                if (Random.value < mutationRate)
                    brain.W2[i, j] += GaussianNoise(mutationStrength);

        for (int i = 0; i < brain.b1.Length; i++)
            if (Random.value < mutationRate)
                brain.b1[i] += GaussianNoise(mutationStrength);

        for (int i = 0; i < brain.b2.Length; i++)
            if (Random.value < mutationRate)
                brain.b2[i] += GaussianNoise(mutationStrength);

        return brain;
    }

    private float GaussianNoise(float stdDev)
    {
        float u1 = 1.0f - Random.value;
        float u2 = 1.0f - Random.value;

        float randStdNormal = Mathf.Sqrt(-2.0f * Mathf.Log(u1)) * Mathf.Sin(2.0f * Mathf.PI * u2);

        return randStdNormal * stdDev;
    }

    public void HappyEnding()
    {
        CancelInvoke(nameof(Evolve));
        var bestBrain = GetElite()[0];

        foreach (var rocket in populationRockets)
        {
            Destroy(rocket);
        }

        var bestRocket = Instantiate(rocketPrefab, rocketSpawn.position, Quaternion.identity);
        bestRocket.GetComponent<RocketBrain>().brain = bestBrain.brain;
    }
}