using UnityEngine;
using TMPro;

public class ProfessorController : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private bool isDragging = false;
    public int frustration = 0;
    public TMP_Text frustrationText;
    public TMP_Text GameOverText;
    public GameObject GameClearText;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //矢印キーを押したときにオブジェクトを移動させる
        if(Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(Vector2.up * Time.deltaTime * 5);
        }
        else if(Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(Vector2.down * Time.deltaTime * 5);
        }
        else if(Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Translate(Vector2.left * Time.deltaTime * 5);
        }
        else if(Input.GetKey(KeyCode.RightArrow))
        {
            transform.Translate(Vector2.right * Time.deltaTime * 5);
        }

        if (Input.GetMouseButtonDown(0))
        {

            // Add your code here to handle the mouse button down event
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
            if (hit.collider != null && hit.collider.gameObject == gameObject)
            {
                isDragging = true;
            }

        }
        if (Input.GetMouseButton(0))//左クリックをしている間
        {
            if (isDragging)
            {
                // Add your code here to handle the mouse button hold event
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                transform.position = new Vector2(mousePos.x, mousePos.y);
            }
        }
        if (Input.GetMouseButtonUp(0))//左クリックを離したとき
        {
            // Add your code here to handle the mouse button up event
            if (isDragging)
            {
                isDragging = false;
            }
        }

    }
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject)
        {
            Debug.Log("不満が溜まった！");
            frustration +=10;
            if(frustration >= 100)
            { Debug.Log("ゲームオーバー！");
                //ゲームオーバー処理をここに書く
                GameOverText.gameObject.SetActive(true);
                Time.timeScale = 0f; // ゲームを停止する

            }

            frustrationText.text = "不満度: " + frustration.ToString();
            //Destroy(collision.gameObject);
        }
    }
     
    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("ゴールに到達！");
        if (other.CompareTag("Goal"))
        {

            Debug.Log("ゲームクリア！");
            //ゲームクリア処理をここに書く
            GameClearText.SetActive(true);
            Time.timeScale = 0f; // ゲームを停止する

        }
    }
}