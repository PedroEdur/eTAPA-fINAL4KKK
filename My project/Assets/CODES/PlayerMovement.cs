
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float velocidade = 5f;
    public float forcaPulo = 7f;

    public SpriteRenderer spriteRenderer;

    private Rigidbody2D rb;
    private bool estaNoChao;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float movimento = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
            movimento = -1f;

        if (Keyboard.current.rightArrowKey.isPressed)
            movimento = 1f;

        // Movimentação
        rb.linearVelocity = new Vector2(
            movimento * velocidade,
            rb.linearVelocity.y
        );

        // Virar o sprite sem alterar seu tamanho
        if (movimento < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (movimento > 0)
        {
            spriteRenderer.flipX = false;
        }

        // Pular com espaço
        if (Keyboard.current.spaceKey.wasPressedThisFrame && estaNoChao)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                forcaPulo
            );

            estaNoChao = false;
        }
    }

    // Verificar se está no chão
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            estaNoChao = true;
        }
    }
}
