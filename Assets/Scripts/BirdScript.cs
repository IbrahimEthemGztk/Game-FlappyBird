using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BirdScript : MonoBehaviour
{
    [SerializeField] private float jumpAmount;
    Rigidbody2D rb;
    [SerializeField] private TextMeshProUGUI textMeshPro;
    private int score;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        score = 0;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            rb.velocity = Vector2.up * jumpAmount;
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Scorer")
        {
            score ++;
            textMeshPro.text = score.ToString();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Pipe")
        {
            Time.timeScale = 0;
            Debug.Log("Oyun Bitti");
        }
    }
}
