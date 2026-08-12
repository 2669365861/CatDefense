using UnityEngine;

namespace CatDefense
{
    public sealed class CatTower : MonoBehaviour
    {
        private CatDefenseGame game;
        private SpriteRenderer spriteRenderer;
        private Sprite[] idleFrames;
        private Sprite[] shootFrames;
        private float damage;
        private float fireInterval;
        private float range;
        private float fireTimer;
        private float animationTime;
        private float shootFrameTime;
        private float shootFrameDuration;
        private int animationFrame;
        private bool shooting;

        public int Lane { get; private set; }
        public int TowerType { get; private set; }
        public int Level { get; private set; } = 1;

        public void Initialize(CatDefenseGame owner, int lane, int towerType,
            float baseDamage, float baseFireInterval, float attackRange,
            Sprite[] idleAnimation, Sprite[] shootAnimation)
        {
            game = owner;
            Lane = lane;
            TowerType = towerType;
            damage = baseDamage;
            fireInterval = baseFireInterval;
            range = attackRange;
            idleFrames = idleAnimation;
            shootFrames = shootAnimation;

            spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = idleFrames[0];
            spriteRenderer.sortingOrder = 40 - lane;
        }

        private void Update()
        {
            if (!game.IsGameActive)
                return;

            if (shooting)
                UpdateShootAnimation();
            else
                UpdateIdleAnimation();

            fireTimer -= Time.deltaTime;
            if (fireTimer > 0f)
                return;

            CatEnemy target = game.FindTarget(Lane, transform.position, range);
            if (target == null)
                return;

            fireTimer = fireInterval;
            game.FireProjectile(transform.position + new Vector3(0.58f, 0.1f, 0f), target, damage);
            BeginShootAnimation();
        }

        public void Upgrade()
        {
            Level++;
            damage *= 1.45f;
            fireInterval *= 0.9f;
            transform.localScale *= 1.08f;
        }

        private void UpdateIdleAnimation()
        {
            animationTime += Time.deltaTime * 8f;
            int frame = (int)animationTime % idleFrames.Length;
            if (frame == animationFrame)
                return;

            animationFrame = frame;
            spriteRenderer.sprite = idleFrames[frame];
        }

        private void BeginShootAnimation()
        {
            shooting = true;
            animationFrame = 0;
            shootFrameTime = 0f;
            shootFrameDuration = Mathf.Min(0.055f, fireInterval / shootFrames.Length);
            spriteRenderer.sprite = shootFrames[0];
        }

        private void UpdateShootAnimation()
        {
            shootFrameTime += Time.deltaTime;
            if (shootFrameTime < shootFrameDuration)
                return;

            shootFrameTime -= shootFrameDuration;
            animationFrame++;
            if (animationFrame >= shootFrames.Length)
            {
                shooting = false;
                animationFrame = -1;
                return;
            }

            spriteRenderer.sprite = shootFrames[animationFrame];
        }
    }
}
