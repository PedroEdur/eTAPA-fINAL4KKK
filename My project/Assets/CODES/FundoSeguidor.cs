
using UnityEngine;

public class FundoSeguidor : MonoBehaviour
{
    public Transform player;

    private float posicaoY;
    private float posicaoZ;

    void Start()
    {
        posicaoY = transform.position.y;
        posicaoZ = transform.position.z;
    }

    void LateUpdate()
    {
        transform.position = new Vector3(
            player.position.x,
            posicaoY,
            posicaoZ
        );
    }
}
