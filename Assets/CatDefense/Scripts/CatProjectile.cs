using UnityEngine;

namespace CatDefense
{
    public sealed class CatProjectile : MonoBehaviour
    {
        private const float Speed = 14f;
        private CatEnemy target;
        private float damage;

        public void Initialize(Sprite projectileSprite)
        {
            var spriteRenderer = gameObject.AddComponent<SpriteRenderer>();
            spriteRenderer.sprite = projectileSprite;
            spriteRenderer.sortingOrder = 60;
            transform.localScale = Vector3.one * 0.55f;
            gameObject.SetActive(false);
        }

        public void Launch(Vector3 origin, CatEnemy enemy, float projectileDamage)
        {
            transform.position = origin;
            target = enemy;
            damage = projectileDamage;
            gameObject.SetActive(true);
        }

        private void Update()
        {
            if (target == null || !target.IsAlive)
            {
                gameObject.SetActive(false);
                return;
            }

            Vector3 targetPosition = target.transform.position + Vector3.up * 0.05f;
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, Speed * Time.deltaTime);
            if ((transform.position - targetPosition).sqrMagnitude > 0.025f)
                return;

            target.TakeDamage(damage);
            gameObject.SetActive(false);
        }
    }
}
