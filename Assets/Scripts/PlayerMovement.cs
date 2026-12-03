using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Animator.Play expects state names from Ty@Running 1.controller, not clip names.
    const string RunningStateName = "Running 1";
    const string JumpStateName = "Jump";

    public float playerSpeed = 50;
    public float horizontalSpeed = 30;
    public float rightLimit = 21f;
    public float leftLimit = -32f;
    [Header("Jump")]
    [SerializeField] float jumpDistance = 60f;
    [SerializeField] float jumpSpeed = 25f;
    [SerializeField] bool isRunning;
    [SerializeField] bool isJumping;
    [SerializeField] GameObject charModel;
    [SerializeField] bool comingDown;

    Animator charAnimator;

    float HalfJumpTime => jumpDistance / (2f * Mathf.Max(1f, playerSpeed));

    void Awake()
    {
        charAnimator = charModel.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(isRunning == false)
        {
            isRunning = true;
            StartCoroutine(AddDistance());
        }
        transform.Translate(Vector3.forward * Time.deltaTime * playerSpeed, Space.World);
        if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            if (this.gameObject.transform.position.x > leftLimit)
            {
                transform.Translate(Vector3.left * Time.deltaTime * horizontalSpeed, Space.World);
            }
        }
        if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            if (this.gameObject.transform.position.x < rightLimit)
            {
                transform.Translate(Vector3.left * Time.deltaTime * horizontalSpeed * -1, Space.World);

            }
        }
        if (Input.GetKey(KeyCode.Space))
        {
            if(isJumping == false)
            {
                isJumping = true;
                charAnimator.Play(JumpStateName);
                StartCoroutine(JumpKey());
            }
        }
        if(isJumping == true)
        {
            if(comingDown == false)
            {
                transform.Translate(Vector3.up * Time.deltaTime * jumpSpeed, Space.World);
            }
            else
            {
                transform.Translate(Vector3.up * Time.deltaTime * -jumpSpeed, Space.World);
            }
        }
    }
    IEnumerator AddDistance()
    {
        yield return new WaitForSeconds(0.65f);
        MasterInfo.distanceRun += 1;
        isRunning = false;
    }
    IEnumerator JumpKey()
    {
        yield return new WaitForSeconds(HalfJumpTime);
        comingDown = true;
        yield return new WaitForSeconds(HalfJumpTime);
        charAnimator.Play(RunningStateName);
        comingDown = false;
        isJumping = false;
    }
}