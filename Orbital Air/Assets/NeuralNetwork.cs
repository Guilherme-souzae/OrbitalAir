using UnityEngine;

public class NeuralNetwork
{
    private int inputSize = 8;
    private int hiddenSize = 7;
    private int outputSize = 3;

    public float[,] W1; // hidden layer weights
    public float[,] W2; // output layer weights
    public float[] b1; // hidden layer biases
    public float[] b2; // output layer biases

    public NeuralNetwork()
    {
        W1 = new float[inputSize, hiddenSize];
        W2 = new float[hiddenSize, outputSize];
        b1 = new float[hiddenSize];
        b2 = new float[outputSize];
    }
    public NeuralNetwork Clone()
    {
        NeuralNetwork clone = new NeuralNetwork();
        System.Array.Copy(W1, clone.W1, W1.Length);
        System.Array.Copy(W2, clone.W2, W2.Length);
        System.Array.Copy(b1, clone.b1, b1.Length);
        System.Array.Copy(b2, clone.b2, b2.Length);
        return clone;
    }

    public void Randomize()
    {
        W1 = new float[inputSize, hiddenSize];
        W2 = new float[hiddenSize, outputSize];
        b1 = new float[hiddenSize];
        b2 = new float[outputSize];
        for (int i = 0; i < inputSize; i++)
            for (int j = 0; j < hiddenSize; j++)
                W1[i, j] = Random.Range(-1f, 1f);

        for (int i = 0; i < hiddenSize; i++)
            for (int j = 0; j < outputSize; j++)
                W2[i, j] = Random.Range(-1f, 1f);

        for (int i = 0; i < hiddenSize; i++)
            b1[i] = Random.Range(-1f, 1f);

        for (int i = 0; i < outputSize; i++)
            b2[i] = Random.Range(-1f, 1f);
    }

    public float[] Forward(float[] inputs)
    {
        float[] hidden = new float[hiddenSize];
        for (int i = 0; i < hiddenSize; i++)
        {
            hidden[i] = b1[i];
            for (int j = 0; j < inputSize; j++)
                hidden[i] += inputs[j] * W1[j, i];
            hidden[i] = ReLU(hidden[i]);
        }
        float[] outputs = new float[outputSize];
        for (int i = 0; i < outputSize; i++)
        {
            outputs[i] = b2[i];
            for (int j = 0; j < hiddenSize; j++)
                outputs[i] += hidden[j] * W2[j, i];

            outputs[i] = Sigmoid(outputs[i]);
        }
        return outputs;
    }

    private float ReLU(float x) => Mathf.Max(0f, x);
    private float Sigmoid(float x) => 1f / (1f + Mathf.Exp(-x));
}
