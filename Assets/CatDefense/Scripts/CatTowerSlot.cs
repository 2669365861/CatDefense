using UnityEngine;

namespace CatDefense
{
    public sealed class CatTowerSlot : MonoBehaviour
    {
        [SerializeField] private CatDefenseGame game;
        [SerializeField] private int lane;
        [SerializeField] private SpriteRenderer slotRenderer;
        [SerializeField] private TextMesh levelText;

        public int Lane => lane;
        public CatTower Tower { get; private set; }

        public void Configure(CatDefenseGame owner, int slotLane, SpriteRenderer visual, TextMesh label)
        {
            game = owner;
            lane = slotLane;
            slotRenderer = visual;
            levelText = label;
        }

        private void OnMouseDown()
        {
            game.UseSlot(this);
        }

        public void Deploy(CatTower tower)
        {
            Tower = tower;
            slotRenderer.color = new Color(1f, 1f, 1f, 0.24f);
            RefreshLevel();
        }

        public void RefreshLevel()
        {
            levelText.text = Tower == null ? "+" : $"Lv.{Tower.Level}";
            levelText.color = Tower == null ? new Color(0.2f, 0.26f, 0.3f) : Color.white;
        }
    }
}
