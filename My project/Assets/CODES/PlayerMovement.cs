
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movimentação")]
    public float velocidade = 5f;
    public float forcaPulo = 7f;

    [Header("Componentes")]
    public SpriteRenderer spriteRenderer;
    public Animator animator;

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

        // Movimentação
        if (Keyboard.current.leftArrowKey.isPressed)
            movimento = -1f;

        if (Keyboard.current.rightArrowKey.isPressed)
            movimento = 1f;

        rb.linearVelocity = new Vector2(
            movimento * velocidade,
            rb.linearVelocity.y
        );

        // Virar o personagem
        if (movimento < 0)
        {
            spriteRenderer.flipX = true;
        }
        else if (movimento > 0)
        {
            spriteRenderer.flipX = false;
        }

        // Atualizar animação de caminhada
        animator.SetFloat("Velocidade", Mathf.Abs(movimento));

        // Atualizar animação de pulo
        animator.SetBool("Pulando", !estaNoChao);

        // Pular com espaço
        if (Keyboard.current.spaceKey.wasPressedThisFrame && estaNoChao)
        {
            rb.linearVelocity = new Vector2(
                rb.linearVelocity.x,
                forcaPulo
            );

            estaNoChao = false;

            animator.SetBool("Pulando", true);
        }
    }

    // Detectar quando toca o chão
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            estaNoChao = true;
        }
    }
}
