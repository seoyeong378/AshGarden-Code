using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class Player_Move : MonoBehaviour
{
    [SerializeField] LayerMask groundMask = ~0;

    public float m_fSpeed = 5f;
    public float walkThreshold = 0.05f;
    public float m_fTurn = 12f;

    Rigidbody rb;
    Animator anim;


    // 키보드 이동용
    Vector3 moveInputWorld;
    bool keyboardMoving;
    bool MouseMoving;
    Vector3 prevPos;
    Shooting Shooting;


    Vector2 uiInput;

    //클릭 이동
    public enum MOVE_SELECT { UP, DOWN, L, R }

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponent<Animator>();
        Shooting = gameObject.GetComponent<Shooting>();
        prevPos = rb.position;
    }

    void Update()
    {
        Vector2 wasd = Vector2.zero;
        //키보드
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed) wasd.y += 1;
            if (Keyboard.current.sKey.isPressed) wasd.y -= 1;
            if (Keyboard.current.dKey.isPressed) wasd.x += 1;
            if (Keyboard.current.aKey.isPressed) wasd.x -= 1;
        }

        wasd += uiInput;
        keyboardMoving = wasd.sqrMagnitude > 0.001f;
        MouseMoving = uiInput.sqrMagnitude > 0.001f;
       

        if (keyboardMoving)
        {

            Transform cam = Camera.main.transform;
            Vector3 camForward = cam.forward; camForward.y = 0f; camForward.Normalize();
            Vector3 camRight = cam.right; camRight.y = 0f; camRight.Normalize();

            moveInputWorld = (camRight * wasd.x + camForward * wasd.y);
            if (moveInputWorld.sqrMagnitude > 1f) moveInputWorld.Normalize();


        }


    }

    void FixedUpdate()
    {
        // 키보드
        if (keyboardMoving || MouseMoving)
        {
            Sound sound;
            sound = GetComponent<Sound>();
            //sound.Player_Work();
            sound.Player_Shooting();
          
            MoveAndRotate(moveInputWorld);
            anim.SetTrigger("Shoot");
            // Shooting.Set_Shooting = false;
            Shooting.Set_Shooting = true;
            return; 
        }
  

        else
        {
            anim.SetFloat("Speed", 0f);
            Shooting.Set_Shooting = true;
            prevPos = rb.position;
        }
    }

    void MoveAndRotate(Vector3 dirNormalized)
    {
        // 회전
        if (dirNormalized.sqrMagnitude > 0.0001f)
        {
            Quaternion targetRot = Quaternion.LookRotation(dirNormalized);
            Quaternion newRot = Quaternion.Slerp(rb.rotation, targetRot, m_fTurn * Time.fixedDeltaTime);
            rb.MoveRotation(newRot);
        }

        // 이동
        Vector3 nextPos = rb.position + dirNormalized * m_fSpeed * Time.fixedDeltaTime;
        rb.MovePosition(nextPos);

        // 애니 Speed 갱신
        float moveSpeed = (nextPos - prevPos).magnitude / Time.fixedDeltaTime;
        prevPos = nextPos;

        anim.SetFloat("Speed", moveSpeed < walkThreshold ? 0f : moveSpeed);
    }

    

    public void SetUiMove(MOVE_SELECT dir, bool pressed)
    {
        if (!pressed)
        {
            uiInput = Vector2.zero;
            return;
        }

        switch (dir)
        {
            case MOVE_SELECT.UP: uiInput = Vector2.up; break;
            case MOVE_SELECT.DOWN: uiInput = Vector2.down; break;
            case MOVE_SELECT.L: uiInput = Vector2.left; break;
            case MOVE_SELECT.R: uiInput = Vector2.right; break;
        }
    }

}