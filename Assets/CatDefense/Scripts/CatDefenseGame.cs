using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting;
using UnityEngine.UI;

namespace CatDefense
{
    public sealed class CatDefenseGame : MonoBehaviour
    {
        [Serializable]
        public sealed class SpriteSet
        {
            public Sprite[] frames;
        }

        [Header("Level")]
        [SerializeField] private int totalWaves = 5;
        [SerializeField] private int initialCoins = 450;
        [SerializeField] private int wallMaxHealth = 100;
        [SerializeField] private float timeBetweenWaves = 2f;

        [Header("Scene References")]
        [SerializeField] private Transform enemyRoot;
        [SerializeField] private Transform projectileRoot;
        [SerializeField] private CatTowerSlot[] towerSlots;
        [SerializeField] private Sprite projectileSprite;
        [SerializeField] private Sprite[] towerCardSprites;
        [SerializeField] private SpriteSet[] towerIdleAnimations;
        [SerializeField] private SpriteSet[] towerShootAnimations;
        [SerializeField] private SpriteSet[] enemyWalkAnimations;
        [SerializeField] private SpriteSet[] enemyDeadAnimations;

        [Header("HUD")]
        [SerializeField] private Text coinText;
        [SerializeField] private Text waveText;
        [SerializeField] private Text wallText;
        [SerializeField] private Text hintText;
        [SerializeField] private Button[] towerCardButtons;
        [SerializeField] private Image[] towerCardBorders;
        [SerializeField] private Button pauseButton;
        [SerializeField] private Button resumeButton;
        [SerializeField] private Button[] restartButtons;
        [SerializeField] private GameObject pausePanel;
        [SerializeField] private GameObject winPanel;
        [SerializeField] private GameObject losePanel;

        private readonly List<CatEnemy> enemies = new List<CatEnemy>(64);
        private readonly List<CatEnemy>[] enemyPools =
        {
            new List<CatEnemy>(16),
            new List<CatEnemy>(16),
            new List<CatEnemy>(16)
        };
        private readonly List<CatProjectile> projectilePool = new List<CatProjectile>(48);
        private readonly WaitForSeconds[] spawnDelays = new WaitForSeconds[6];
        private readonly int[] towerCosts = { 100, 140, 180 };
        private readonly float[] towerDamages = { 18f, 11f, 38f };
        private readonly float[] towerFireIntervals = { 0.7f, 0.34f, 1.15f };
        private readonly float[] towerRanges = { 13f, 11f, 15f };

        private int coins;
        private int wallHealth;
        private int currentWave;
        private int selectedTowerType;
        private bool gameEnded;
        private bool paused;

        public bool IsGameActive => !gameEnded && !paused;

        private void Awake()
        {
            Time.timeScale = 1f;
            if (GarbageCollector.isIncremental)
                GarbageCollector.incrementalTimeSliceNanoseconds = 1000000;

            coins = initialCoins;
            wallHealth = wallMaxHealth;
            selectedTowerType = 0;

            for (int wave = 1; wave <= totalWaves; wave++)
                spawnDelays[wave] = new WaitForSeconds(Mathf.Max(0.38f, 0.85f - wave * 0.06f));
            pausePanel.SetActive(false);
            winPanel.SetActive(false);
            losePanel.SetActive(false);

            for (int i = 0; i < towerCardButtons.Length; i++)
            {
                int towerType = i;
                towerCardButtons[i].onClick.AddListener(() => SelectTowerType(towerType));
            }

            pauseButton.onClick.AddListener(TogglePause);
            resumeButton.onClick.AddListener(TogglePause);
            for (int i = 0; i < restartButtons.Length; i++)
                restartButtons[i].onClick.AddListener(RestartLevel);

            RefreshHud();
            RefreshCardSelection();
        }

        private void Start()
        {
            PrewarmPools();
            StartCoroutine(RunWaves());
        }

        private IEnumerator RunWaves()
        {
            hintText.text = "选择猫咪，再点击左侧防守位部署";
            yield return new WaitForSeconds(1.5f);

            for (currentWave = 1; currentWave <= totalWaves && !gameEnded; currentWave++)
            {
                int enemyCount = 4 + currentWave * 2;
                hintText.text = $"第 {currentWave} 波来袭！";
                RefreshHud();

                for (int i = 0; i < enemyCount && !gameEnded; i++)
                {
                    SpawnEnemy(i);
                    yield return spawnDelays[currentWave];
                }

                while (enemies.Count > 0 && !gameEnded)
                    yield return null;

                if (gameEnded)
                    yield break;

                if (currentWave < totalWaves)
                {
                    hintText.text = "整备中……点击已有猫咪可升级";
                    yield return new WaitForSeconds(timeBetweenWaves);
                }
            }

            if (!gameEnded)
                FinishGame(true);
        }

        private void PrewarmPools()
        {
            for (int type = 0; type < enemyPools.Length; type++)
            {
                for (int i = 0; i < 16; i++)
                    CreatePooledEnemy(type);
            }

            for (int i = 0; i < 24; i++)
                CreatePooledProjectile();
        }

        private void SpawnEnemy(int indexInWave)
        {
            int type = Mathf.Min(enemyWalkAnimations.Length - 1, (currentWave - 1) / 2);
            if (currentWave >= 4 && indexInWave % 4 == 3)
                type = Mathf.Min(enemyWalkAnimations.Length - 1, type + 1);

            int lane = UnityEngine.Random.Range(0, 3);
            float health = 42f + currentWave * 21f + type * 20f;
            float speed = 0.78f + currentWave * 0.07f - type * 0.05f;
            int reward = 18 + type * 8;
            int wallDamage = 8 + type * 3;
            CatEnemy enemy = GetEnemy(type);
            enemy.transform.position = new Vector3(10.2f + UnityEngine.Random.Range(0f, 0.8f), LaneY(lane), 0f);
            enemy.Activate(lane, health, speed, reward, wallDamage);
            enemies.Add(enemy);
        }

        private CatEnemy GetEnemy(int type)
        {
            List<CatEnemy> pool = enemyPools[type];
            for (int i = 0; i < pool.Count; i++)
            {
                if (!pool[i].gameObject.activeSelf)
                    return pool[i];
            }

            return CreatePooledEnemy(type);
        }

        private CatEnemy CreatePooledEnemy(int type)
        {
            var enemyObject = new GameObject($"Enemy_Type_{type + 1}");
            enemyObject.transform.SetParent(enemyRoot, false);
            var enemy = enemyObject.AddComponent<CatEnemy>();
            enemy.Initialize(this, type, enemyWalkAnimations[type].frames, enemyDeadAnimations[type].frames);
            enemyPools[type].Add(enemy);
            return enemy;
        }

        public void SelectTowerType(int towerType)
        {
            if (gameEnded)
                return;

            selectedTowerType = towerType;
            hintText.text = $"已选择 {TowerName(towerType)}，部署费用 {towerCosts[towerType]}";
            RefreshCardSelection();
        }

        public void UseSlot(CatTowerSlot slot)
        {
            if (!IsGameActive)
                return;

            if (slot.Tower == null)
            {
                int cost = towerCosts[selectedTowerType];
                if (!TrySpendCoins(cost))
                {
                    hintText.text = "金币不足，消灭敌人可获得金币";
                    return;
                }

                slot.Deploy(CreateTower(slot, selectedTowerType));
                hintText.text = $"{TowerName(selectedTowerType)} 已部署";
                return;
            }

            int upgradeCost = 90 + slot.Tower.Level * 70;
            if (slot.Tower.Level >= 3)
            {
                hintText.text = "这只猫咪已经满级";
                return;
            }

            if (!TrySpendCoins(upgradeCost))
            {
                hintText.text = $"升级需要 {upgradeCost} 金币";
                return;
            }

            slot.Tower.Upgrade();
            slot.RefreshLevel();
            hintText.text = $"猫咪升级到 Lv.{slot.Tower.Level}";
        }

        private CatTower CreateTower(CatTowerSlot slot, int towerType)
        {
            var towerObject = new GameObject($"{TowerName(towerType)}_Tower");
            towerObject.transform.SetParent(slot.transform, false);
            towerObject.transform.localPosition = new Vector3(0f, 0.08f, -0.1f);
            var tower = towerObject.AddComponent<CatTower>();
            tower.Initialize(this, slot.Lane, towerType,
                towerDamages[towerType], towerFireIntervals[towerType], towerRanges[towerType],
                towerIdleAnimations[towerType].frames,
                towerShootAnimations[towerType].frames);
            return tower;
        }

        public CatEnemy FindTarget(int lane, Vector3 origin, float range)
        {
            CatEnemy best = null;
            float bestX = float.MaxValue;
            float maxX = origin.x + range;

            for (int i = 0; i < enemies.Count; i++)
            {
                CatEnemy enemy = enemies[i];
                if (!enemy.IsAlive || enemy.Lane != lane)
                    continue;

                float x = enemy.transform.position.x;
                if (x >= origin.x - 0.2f && x <= maxX && x < bestX)
                {
                    best = enemy;
                    bestX = x;
                }
            }

            return best;
        }

        public void FireProjectile(Vector3 origin, CatEnemy target, float damage)
        {
            CatProjectile projectile = null;
            for (int i = 0; i < projectilePool.Count; i++)
            {
                if (!projectilePool[i].gameObject.activeSelf)
                {
                    projectile = projectilePool[i];
                    break;
                }
            }

            if (projectile == null)
                projectile = CreatePooledProjectile();

            projectile.Launch(origin, target, damage);
        }

        private CatProjectile CreatePooledProjectile()
        {
            var projectileObject = new GameObject("CatBullet");
            projectileObject.transform.SetParent(projectileRoot, false);
            var projectile = projectileObject.AddComponent<CatProjectile>();
            projectile.Initialize(projectileSprite);
            projectilePool.Add(projectile);
            return projectile;
        }

        public void EnemyKilled(CatEnemy enemy, int reward)
        {
            enemies.Remove(enemy);
            coins += reward;
            RefreshCoinText();
        }

        public void EnemyReachedWall(CatEnemy enemy, int damage)
        {
            enemies.Remove(enemy);
            enemy.Deactivate();
            wallHealth = Mathf.Max(0, wallHealth - damage);
            RefreshHud();
            if (wallHealth <= 0)
                FinishGame(false);
        }

        public void TogglePause()
        {
            if (gameEnded)
                return;

            paused = !paused;
            pausePanel.SetActive(paused);
            Time.timeScale = paused ? 0f : 1f;
        }

        public void RestartLevel()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private bool TrySpendCoins(int amount)
        {
            if (coins < amount)
                return false;

            coins -= amount;
            RefreshCoinText();
            return true;
        }

        private void FinishGame(bool won)
        {
            gameEnded = true;
            StopAllCoroutines();
            hintText.text = won ? "防守成功！" : "城墙被攻破了";
            winPanel.SetActive(won);
            losePanel.SetActive(!won);
            Time.timeScale = 0f;
        }

        private void RefreshHud()
        {
            RefreshCoinText();
            waveText.text = $"Wave {Mathf.Clamp(currentWave, 1, totalWaves)} / {totalWaves}";
            wallText.text = $"WALL  {wallHealth} / {wallMaxHealth}";

            for (int i = 0; i < towerCardButtons.Length; i++)
                towerCardButtons[i].interactable = !gameEnded;
        }

        private void RefreshCoinText()
        {
            coinText.text = coins.ToString();
        }

        private void RefreshCardSelection()
        {
            for (int i = 0; i < towerCardBorders.Length; i++)
                towerCardBorders[i].enabled = i == selectedTowerType;
        }

        private static float LaneY(int lane)
        {
            return 2.35f - lane * 2.35f;
        }

        private static string TowerName(int towerType)
        {
            switch (towerType)
            {
                case 0: return "水枪猫";
                case 1: return "突击猫";
                default: return "狙击猫";
            }
        }
    }
}
