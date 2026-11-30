using UnityEngine;
using System.Collections;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f;
    
    [Header("Equipment Slots")]
    public ToolItem swordTool;
    public ToolItem pickaxeTool;
    public ToolItem equippedTool;

    [Header("Hit Settings")]
    public LayerMask interactableLayer;
    public float hitOffset = 0.8f;
    public float interactRadius = 0.6f;

    [Header("Visuals")]
    public SpriteRenderer toolDisplay;
    public Vector2 handOffset = new Vector2(0.35f, -0.1f);

    private Rigidbody2D rb;
    private Vector2 movement;
    private Vector2 lastFacingDirection = Vector2.down;
    private bool isSwinging = false;
    private bool facingRight = true;

    private Animator anim;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        if (swordTool != null) swordTool.ResetToDefault();
        if (pickaxeTool != null) pickaxeTool.ResetToDefault();

        if (equippedTool == null && pickaxeTool != null)
        {
            equippedTool = pickaxeTool;
        }
        UpdateToolDisplay();
    }

    private void Start()
    {
        anim = GetComponent<Animator>();
        UpdateWeaponPositionAndRotation(); // จัดตำแหน่งอาวุธทันทีตอนเริ่มเกม
    }

    private void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // อัปเดตแอนิเมชันเดิน 4 ทิศ (Blend Tree)
        bool isMoving = movement.sqrMagnitude > 0.01f;
        if (anim != null)
        {
            anim.SetBool("isWalking", isMoving);
            if (isMoving)
            {
                anim.SetFloat("MoveX", movement.x);
                anim.SetFloat("MoveY", movement.y);
            }
        }

        // ถ้ามีการเดิน และไม่ได้กำลังฟันอาวุธอยู่ ให้อัปเดตทิศทาง
        if (movement != Vector2.zero && !isSwinging)
        {
            lastFacingDirection = movement.normalized;

            // อัปเดตฝั่งอาวุธเฉพาะตอนกดเดินซ้าย-ขวา (เดินขึ้น-ลงจะอยู่ฝั่งเดิม)
            if (movement.x > 0) facingRight = true;
            else if (movement.x < 0) facingRight = false;

            UpdateWeaponPositionAndRotation();
        }

        // เปลี่ยนอาวุธพร้อมอัปเดตภาพ
        if (Input.GetKeyDown(KeyCode.Alpha1) && swordTool != null)
        {
            equippedTool = swordTool;
            UpdateToolDisplay();
        }
        if (Input.GetKeyDown(KeyCode.Alpha2) && pickaxeTool != null)
        {
            equippedTool = pickaxeTool;
            UpdateToolDisplay();
        }
        
        if (Input.GetKeyDown(KeyCode.Space))
        {
            UseTool();
        }
    }

    private void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement.normalized * moveSpeed * Time.fixedDeltaTime);
    }

    private void UpdateWeaponPositionAndRotation()
    {
        if (toolDisplay == null) return;

        // 1. วางตำแหน่งด้ามให้ตรงมือซ้ายหรือขวา
        float posX = facingRight ? handOffset.x : -handOffset.x;
        toolDisplay.transform.localPosition = new Vector3(posX, handOffset.y, 0f);

        // 2. ตั้งอาวุธตรง และกลับด้านให้หัวขุดหันออกด้านนอกเสมอ
        toolDisplay.transform.rotation = Quaternion.identity;
        toolDisplay.flipX = facingRight;
    }

    public void UseTool()
    {
        if (equippedTool == null || isSwinging) return;

        Vector2 hitCenter = (Vector2)transform.position + (lastFacingDirection * hitOffset);
        Collider2D hit = Physics2D.OverlapCircle(hitCenter, interactRadius, interactableLayer);
        
        if (hit != null)
        {
            CraftingStation station = hit.GetComponent<CraftingStation>();
            if (station != null)
            {
                station.Interact();
                return; 
            }

            ResourceNode node = hit.GetComponent<ResourceNode>();
            if (node != null) node.OnHit(equippedTool);
        }

        StartCoroutine(SwingWeaponRoutine());
    }

    public void UpdateToolDisplay()
    {
        if (toolDisplay != null && equippedTool != null)
        {
            toolDisplay.sprite = equippedTool.toolSprite;
        }
    }

    private IEnumerator SwingWeaponRoutine()
    {
        isSwinging = true;
        
        Transform weaponTransform = toolDisplay.transform;
        Quaternion startRotation = weaponTransform.rotation;

        // สวิงลงด้านหน้าให้ถูกฝั่ง (หันขวาหมุน -90, หันซ้ายหมุน +90)
        float swingAngle = facingRight ? -90f : 90f;
        Quaternion endRotation = startRotation * Quaternion.Euler(0, 0, swingAngle);

        float swingDuration = 0.15f;
        float elapsed = 0f;

        while (elapsed < swingDuration)
        {
            elapsed += Time.deltaTime;
            weaponTransform.rotation = Quaternion.Slerp(startRotation, endRotation, elapsed / swingDuration);
            yield return null;
        }

        weaponTransform.rotation = startRotation;
        isSwinging = false;
    }

    private void OnDrawGizmosSelected()
    {
        Vector2 hitCenter = (Vector2)transform.position + (lastFacingDirection * hitOffset);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(hitCenter, interactRadius);
    }
}