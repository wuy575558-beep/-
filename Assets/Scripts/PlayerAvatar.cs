using UnityEngine;

public class PlayerAvatar : MonoBehaviour
{
	public GameController Game;

	public float Speed = 190f;

	private SpriteRenderer sr;

	private Rigidbody2D rb;

	private Sprite[] frames;

	private SpriteRenderer shadow;

	private Vector2 moveDir;

	private float animTime;

	private int lastRow = 2;

	public void Setup(Sprite[] playerFrames, SpriteRenderer renderer, Rigidbody2D body)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		frames = playerFrames;
		sr = renderer;
		rb = body;
		shadow = SpriteFactory.CircleSprite(((Component)this).transform, "Shadow", 0f, 2f, 46f, 14f, new Color(0f, 0f, 0f, 0.3f), 0);
		SetFrame(18);
	}

	public void Teleport(Vector3 position)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		((Component)this).transform.position = new Vector3(position.x, position.y, 0f);
		if ((Object)(object)rb != (Object)null)
		{
			rb.position = new Vector2(position.x, position.y);
		}
		moveDir = Vector2.zero;
		SetFrame(lastRow * 9);
	}

	public void FaceDown()
	{
		lastRow = 2;
		SetFrame(18);
	}

	private void Update()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		if ((Object)(object)Game == (Object)null || !Game.CanPlayerMove)
		{
			moveDir = Vector2.zero;
			SetFrame(lastRow * 9);
			UpdateSorting();
			return;
		}
		float num = 0f;
		float num2 = 0f;
		if (Input.GetKey((KeyCode)97) || Input.GetKey((KeyCode)276))
		{
			num -= 1f;
		}
		if (Input.GetKey((KeyCode)100) || Input.GetKey((KeyCode)275))
		{
			num += 1f;
		}
		if (Input.GetKey((KeyCode)119) || Input.GetKey((KeyCode)273))
		{
			num2 += 1f;
		}
		if (Input.GetKey((KeyCode)115) || Input.GetKey((KeyCode)274))
		{
			num2 -= 1f;
		}
		moveDir = new Vector2(num, num2);
		if (((Vector2)(ref moveDir)).sqrMagnitude > 1f)
		{
			moveDir = ((Vector2)(ref moveDir)).normalized;
		}
		if (((Vector2)(ref moveDir)).sqrMagnitude > 0.01f)
		{
			animTime += Time.deltaTime;
			if (Mathf.Abs(num2) > Mathf.Abs(num))
			{
				lastRow = ((!(num2 > 0f)) ? 2 : 0);
			}
			else
			{
				lastRow = ((num < 0f) ? 1 : 3);
			}
			int frame = lastRow * 9 + 1 + (int)(animTime * 10f) % 8;
			SetFrame(frame);
		}
		else
		{
			animTime = 0f;
			SetFrame(lastRow * 9);
		}
		UpdateSorting();
	}

	private void FixedUpdate()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (!((Object)(object)Game == (Object)null) && Game.CanPlayerMove && ((Vector2)(ref moveDir)).sqrMagnitude > 0.001f)
		{
			rb.MovePosition(rb.position + moveDir * Speed * Time.fixedDeltaTime);
		}
	}

	private void SetFrame(int index)
	{
		if (frames != null && frames.Length != 0)
		{
			index = Mathf.Clamp(index, 0, frames.Length - 1);
			if ((Object)(object)sr.sprite != (Object)(object)frames[index])
			{
				sr.sprite = frames[index];
			}
		}
	}

	private void UpdateSorting()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		int num = 10000 - Mathf.RoundToInt(((Component)this).transform.position.y);
		((Renderer)sr).sortingOrder = num + 2;
		if ((Object)(object)shadow != (Object)null)
		{
			((Renderer)shadow).sortingOrder = num + 1;
		}
	}
}
