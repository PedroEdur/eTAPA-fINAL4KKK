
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

    [Header("Efeitos Sonoros")]
    public AudioSource audioPulo;
    public AudioSource audioPassos;
    public AudioSource audioCenario;

    private Rigidbody2D rb;
    private bool estaNoChao;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        // Música de fundo
        if (audioCenario != null)
        {
            audioCenario.loop = true;
            audioCenario.Play();
        }

        // Configurar passos
        if (audioPassos != null)
        {
            audioPassos.loop = true;
        }
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        float movimento = 0f;

        // Movimentação pelas setas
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

        // Animação de caminhada
        animator.SetFloat("Velocidade", Mathf.Abs(movimento));

        // Animação de pulo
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

            // Som do pulo
            if (audioPulo != null)
            {
                audioPulo.Play();
            }
        }

        // Som dos passos
        if (movimento != 0 && estaNoChao)
        {
            if (audioPassos != null && !audioPassos.isPlaying)
            {
                audioPassos.Play();
            }
        }
        else
        {
            if (audioPassos != null && audioPassos.isPlaying)
            {
                audioPassos.Stop();
            }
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

    // Detectar quando sai do chão
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            estaNoChao = false;
        }
    }
}
