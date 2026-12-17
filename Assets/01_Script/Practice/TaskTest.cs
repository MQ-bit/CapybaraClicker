using UnityEngine;

public class TaskTest : MonoBehaviour
{
    public Transform Cube;

    private void Start()
    {
        Debug.Log("1.주문 받기");
        MakeCoffee();
        Debug.Log("2.다음 손님 받기");
    }

    private void MakeCoffee()
    {
        long sum = 0;
        for (long i = 0; i < 20000000; i++)
        {
            sum += i;
        }
        Debug.Log(sum);
    }

    private void Update()
    {
        Cube.Rotate(new Vector3(0, 0, 90f * Time.deltaTime));
    }
}
