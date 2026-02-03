using UnityEngine;

public class BuggyPlayerController : MonoBehaviour
{
    // 【Trap 1】スペルミス。後で他の箇所と整合性が取れなくなる
    public float spped = 5.0f; 
    
    private Rigidbody2D rb;
    private bool isGrounded;

    void Start()
    {
        // 【Trap 2】古い書き方 & 文字列指定。タイプセーフじゃない
        rb = GetComponent("Rigidbody2D"); 
    }

    // 【Trap 3】Updates!? Sが多い。これでは毎フレーム呼ばれない
    void Updates() 
    {
        float move = Input.GetAxis("Horizontal");
        
        // 【Trap 4】speedという変数は存在しない（sppedだから）。コンパイルエラーになる
        // さらに、velocityのYを維持しない書き方をすると落下挙動がおかしくなる（今回はY維持してるが記述が怪しい）
        rb.velocity = new Vector2(move * speed, rb.velocity.y);

        // 【Trap 5】isGroundedのフラグ管理が機能していないため、ここに入れない可能性
        if (Input.GetButtonDown("Jump") && isGrounded == true)
        {
            // ジャンプ処理
            rb.velocity = new Vector2(rb.velocity.x, 10);
        }
    }

    // 【Trap 6】決定的バグ。2Dゲームなのに3D用の衝突判定を使っている。
    // そのため、接地判定が永遠にtrueにならず、ジャンプできない（もしコンパイルが通っても）。
    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Ground")
        {
            isGrounded = true;
        }
    }
}