using UnityEngine;

namespace IL6
{
    /// <summary>
    /// 주변 반경 내 좀비에게 지속 화염 대미지. 건물을 방어하는 핵심 요소.
    /// 추가: 시야 반경, 황금빛 글로우, 모닥불의 지속 HP 소모.
    /// </summary>
    public sealed class CampfireAura : MonoBehaviour
    {
        public float Radius = 2.5f;
        [Tooltip("런타임에 BalanceConfig.BonfireDamagePerSec으로 덮어씀")]
        public float DamagePerSecond = 2.5f;
        public float TickInterval = 0.5f;

        // 연료 — 100 단위, 초당 1 씩 감소 (약 100초 지속). 0 되면 꺼짐.
        public float MaxFuel = 100f;
        public float Fuel = 100f;
        public float BurnRatePerSec = 1f;
        public bool IsActive => Fuel > 0f;
        public const int PreparedHpPercent = 75;

        public static float DefenseMultiplier(bool isNight, BuildingKind kind, int currentHp, int maxHp)
        {
            return isNight && kind == BuildingKind.Campfire && maxHp > 0
                && currentHp >= maxHp * (PreparedHpPercent / 100f) ? 1.5f : 1f;
        }

        // ── 시야 반경 (VisionMask 에서 밝은 원으로 표시) ──────────────────
        /// <summary>기본 시야 반경 (유닛). HP에 따라 동적으로 축소됨.</summary>
        public float BaseVisionRadius = 3.0f;
        /// <summary>현재 HP 비율에 따라 보정된 실시간 시야 반경.</summary>
        public float VisionRadius { get; private set; }

        private float _tickAccum;
        private float _drainAccum;
        private SpriteRenderer _sr;
        private Color _baseColor;

        // ── 글로우 이펙트 ────────────────────────────────────────────────────
        private SpriteRenderer _glowSr;
        private float _glowPhase;
        public SpriteRenderer GlowRenderer => _glowSr;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
            VisionRadius = BaseVisionRadius;
            DamagePerSecond = BalanceConfig.Instance.BonfireDamagePerSec;
        }

        private void Start()
        {
            BuildGlow();
            var building=GetComponent<Building>();
            if(building!=null && building.Kind==BuildingKind.Campfire && GetComponent<CampfireSnowMelt>()==null)
                gameObject.AddComponent<CampfireSnowMelt>();
        }

        /// <summary>황금빛 반투명 원형 글로우 생성. 스프라이트 없으면 ColorFallback 으로 폴백.</summary>
        private void BuildGlow()
        {
            var go = new GameObject("CampfireGlow");
            UnityEngine.SceneManagement.SceneManager.MoveGameObjectToScene(go, gameObject.scene);
            go.transform.position = transform.position;
            go.transform.localScale = Vector3.one;

            _glowSr = go.AddComponent<SpriteRenderer>();
            _glowSr.sortingOrder = -9450; // Above snow, below range decals and all actors.

            // SpriteBank 시도
            Sprite glowSprite = SpriteBank.Load("Effects/41_warm_glow");
            if (glowSprite != null)
            {
                _glowSr.sprite = glowSprite;
                // Use world dimensions, independent of campfire/building root scale.
                var size = glowSprite.bounds.size;
                go.transform.localScale = new Vector3(5.4f / Mathf.Max(.01f,size.x),
                    3.8f / Mathf.Max(.01f,size.y),1f);
            }
            else
            {
                // ColorFallback 원형 폴백
                var cf = go.AddComponent<ColorFallback>();
                cf.Tint = new Color(1f, 0.72f, 0.2f, 0.35f);
                cf.Shape = FallbackShape.Circle;
                cf.Circle = true;
                cf.PixelSize = 64;
            }
            _glowSr.color = new Color(1f, 0.72f, 0.2f, 0.35f);
        }

        public void AddFuel(float amount)
        {
            Fuel = Mathf.Clamp(Fuel + amount, 0f, MaxFuel);
        }

        public void ApplyBuildingLevel(BuildingKind kind, int level)
        {
            float lv = Mathf.Max(1, level);
            switch (kind)
            {
                case BuildingKind.Brazier:
                    Radius = 4.5f + 0.45f * (lv - 1f);
                    BaseVisionRadius = 5.0f + 0.45f * (lv - 1f);
                    DamagePerSecond = 8f + 1.5f * (lv - 1f);
                    MaxFuel = 180f + 25f * (lv - 1f);
                    BurnRatePerSec = 0.8f;
                    break;
                case BuildingKind.Blacksmith:
                    Radius = 3.0f + 0.25f * (lv - 1f);
                    BaseVisionRadius = 3.0f + 0.25f * (lv - 1f);
                    DamagePerSecond = 1f;
                    MaxFuel = 120f + 15f * (lv - 1f);
                    BurnRatePerSec = 0.65f;
                    break;
                default:
                    Radius = 2.5f + 0.25f * (lv - 1f);
                    BaseVisionRadius = 3.0f + 0.25f * (lv - 1f);
                    DamagePerSecond = 6f + 0.75f * (lv - 1f);
                    MaxFuel = 100f + 15f * (lv - 1f);
                    BurnRatePerSec = 1f;
                    break;
            }
            Fuel = Mathf.Min(Fuel, MaxFuel);
            VisionRadius = BaseVisionRadius;
        }

        private void Update()
        {
            // ── 연료 소진 ──────────────────────────────────────────────────
            if (Fuel > 0f) Fuel = Mathf.Max(0f, Fuel - BurnRatePerSec * Time.deltaTime);

            // ── 시각: 꺼지면 어두워짐 ──────────────────────────────────────
            if (_sr != null)
            {
                float k = IsActive ? Mathf.Lerp(0.5f, 1f, Fuel / MaxFuel) : 0.35f;
                var c = _baseColor; c.r *= k; c.g *= k; c.b *= k; _sr.color = c;
            }

            // Campfires decay throughout the day; other heat buildings retain their night drain.
            bool isNight = false;
            var session = GameSession.Instance;
            if (session != null && session.Cycle != null)
                isNight = session.Cycle.Phase == Phase.Night;

            var building = GetComponent<Building>();
            if (building != null && building.CurrentHp > 0 && (building.Kind == BuildingKind.Campfire || isNight))
            {
                float drainPerSec = Mathf.Max(0f,BalanceConfig.Instance.CampfireHpDrainPerSec);
                _drainAccum += drainPerSec * Time.deltaTime;
                int drain = Mathf.FloorToInt(_drainAccum);
                if (drain > 0)
                {
                    _drainAccum -= drain; // Keep fractional damage and elapsed time across frames.
                    building.ConsumeFuelHp(drain);
                }
            }
            else
            {
                _drainAccum = 0f;
            }

            // ── VisionRadius: HP 비율에 따라 축소 ─────────────────────────
            if (building != null && building.MaxHp > 0)
            {
                float hpRatio = (float)building.CurrentHp / building.MaxHp;
                VisionRadius = BaseVisionRadius * (0.3f + 0.7f * hpRatio);
            }
            else
            {
                VisionRadius = BaseVisionRadius;
            }

            // ── 글로우 깜빡임 ──────────────────────────────────────────────
            if (_glowSr != null)
            {
                _glowSr.transform.position = transform.position;
                _glowSr.enabled = true;
                _glowPhase += Time.deltaTime * 1.8f;
                float flicker = 0.35f + 0.08f * Mathf.Sin(_glowPhase * 2.3f)
                                      + 0.04f * Mathf.Sin(_glowPhase * 5.7f);
                bool night = session != null && session.Cycle != null && session.Cycle.Phase == Phase.Night;
                float active = IsActive ? (night ? .8f : .45f) : 0f;
                _glowSr.color = new Color(1f, 0.72f, 0.2f, flicker * active);
            }

            if (!IsActive) return;

            // ── 좀비 대미지 틱 ─────────────────────────────────────────────
            _tickAccum += Time.deltaTime;
            if (_tickAccum < TickInterval) return;
            float defenseMultiplier = building == null
                ? 1f
                : DefenseMultiplier(isNight, building.Kind, building.CurrentHp, building.MaxHp);
            float dmgThisTick = DamagePerSecond * defenseMultiplier * _tickAccum;
            int rounded = Mathf.Max(1, Mathf.RoundToInt(dmgThisTick));
            _tickAccum = 0f;

            var hits = Physics2D.OverlapCircleAll(transform.position, Radius);
            foreach (var h in hits)
            {
                var z = h.GetComponent<Zombie>();
                if (z != null && !z.IsDead) z.TakeDamage(rounded);
            }
        }

        /// <summary>마을 안에 활성 모닥불(연료 > 0) 이 1개라도 있나?</summary>
        public static bool VillageHasHeat(Vector2 villageCenter, float halfSize)
        {
            var auras = Object.FindObjectsByType<CampfireAura>(FindObjectsSortMode.None);
            foreach (var a in auras)
            {
                if (a == null || !a.IsActive) continue;
                Vector2 d = (Vector2)a.transform.position - villageCenter;
                if (Mathf.Abs(d.x) < halfSize && Mathf.Abs(d.y) < halfSize) return true;
            }
            return false;
        }

        private void OnDisable() { if (_glowSr != null) _glowSr.enabled = false; }
        private void OnDestroy() { if (_glowSr != null) Destroy(_glowSr.gameObject); }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(1f, 0.5f, 0.2f, 0.4f);
            Gizmos.DrawWireSphere(transform.position, Radius);
            Gizmos.color = new Color(1f, 0.85f, 0.3f, 0.25f);
            Gizmos.DrawWireSphere(transform.position, VisionRadius > 0 ? VisionRadius : BaseVisionRadius);
        }
    }
}
