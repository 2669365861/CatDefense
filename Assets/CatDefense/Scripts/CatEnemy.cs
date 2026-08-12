using UnityEngine;

namespace CatDefense
{
    public sealed class CatEnemy : MonoBehaviour
    {
        private const float WallX = -3.55f;
        private const float WalkFramesPerSecond = 5f;
        private const float DeathFrameDuration = 0.045f;

        private CatDefenseGame game;
        private SpriteRenderer spriteRenderer;
        private Sprite[] walkFrames;
        private Sprite[] deadFrames;
        private float maxHealth;
        private float health;
        private float speed;
        private float animationTime;
        private float deathFrameTime;
        private int animationFrame;
        private int reward;
        private int wallDamage;
        private bool dying;

        public int Lane { get; private set; }
        public bool IsAlive { get; private set; }

        public void Initialize(CatDefenseGame owner, int type, Sprite[] walking, Sprite[] dyingFrames)
        {
            game = owner;
            walkFrames = walking;
            deadFrames = dyingFrames;
            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = walkFrames[0];
            gameObject.SetActive(false);
        }

        public void Activate(int lane, float hitPoints, float moveSpeed, int coinReward, int damageToWall)
        {
            Lane = lane;
            maxHealth = hitPoints;
            health = hitPoints;
            speed = moveSpeed;
            reward = coinReward;
            wallDamage = damageToWall;
            animationTime = 0f;
            deathFrameTime = 0f;
            animationFrame = 0;
            dying = false;
            IsAlive = true;
            transform.localScale = Vector3.one;
            spriteRenderer.sprite = walkFrames[0];
            spriteRenderer.sortingOrder = 20 - lane;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (dying)
            {
                UpdateDeathAnimation();
                return;
            }

            if (!IsAlive || !game.IsGameActive)
                return;

            transform.position += Vector3.left * (speed * Time.deltaTime);
            animationTime += Time.deltaTime * WalkFramesPerSecond;
            int frame = (int)animationTime % walkFrames.Length;
            if (frame != animationFrame)
            {
                animationFrame = frame;
                spriteRenderer.sprite = walkFrames[frame];
            }

            if (transform.position.x <= WallX)
            {
                IsAlive = false;
                game.EnemyReachedWall(this, wallDamage);
            }
        }

        public void TakeDamage(float damage)
        {
            if (!IsAlive)
                return;

            health -= damage;
            if (health > 0f)
            {
                float hitScale = Mathf.Lerp(0.85f, 1f, health / maxHealth);
                transform.localScale = new Vector3(hitScale, hitScale, 1f);
                return;
            }

            IsAlive = false;
            dying = true;
            animationFrame = 0;
            deathFrameTime = 0f;
            spriteRenderer.sprite = deadFrames[0];
            game.EnemyKilled(this, reward);
        }

        public void Deactivate()
        {
            IsAlive = false;
            dying = false;
            gameObject.SetActive(false);
        }

        private void UpdateDeathAnimation()
        {
            deathFrameTime += Time.deltaTime;
            if (deathFrameTime < DeathFrameDuration)
                return;

            deathFrameTime -= DeathFrameDuration;
            animationFrame++;
            if (animationFrame >= deadFrames.Length)
            {
                Deactivate();
                return;
            }

            spriteRenderer.sprite = deadFrames[animationFrame];
        }
    }
}
