using DG.Tweening;
using Enums;
using UnityEngine;
using ScriptableObjects.GameEvents;
using Monetization;
using Shop;
using UnityEngine.EventSystems;

namespace GameCore
{
    public class BallController : MonoBehaviour
    {
        [SerializeField] private IntEvent OnScoreChanged;
        [SerializeField] private NullEvent OnGameEnded;
        [SerializeField] private NullEvent OnStartMoving;
        [SerializeField] private ParticleSystem dieParticle;
        [SerializeField] private GameObject shieldVisual;

        [SerializeField] private Transform center;
        [SerializeField] private float outsideRadius = 2f;
        [SerializeField] private float insideRadius = 1.3f;
        [SerializeField] private float moveTime = 0.2f;

        [Header("Rotation")]
        [SerializeField] private float speed = 360f;       
        [SerializeField] private float maxSpeed = 1200f;  
        [SerializeField] private float speedIncreaseRate = 50f; 

        [SerializeField] private int increasedScoreByPickingStars = 1;

        [Header("Death Animation")]
        [SerializeField] private float dieScaleTime = 0.5f;
        [SerializeField] private float dieRotationTime = 0.5f;
        [SerializeField] private float dieFadeTime = 0.5f;

        private int _score;
        private float angle;
        private float radius;
        private bool isInside;
        private bool canMove; 

        private SpriteRenderer _spriteRenderer;
        private Vector3 _firstLocalScale;
        private float _firstSpeed ;
        private Color _firstColor;
        private PowerUpRuntimeContext _powerUpContext;

        private void Start()
        {
            _firstSpeed = speed;
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _firstColor = _spriteRenderer.color;
            _firstLocalScale = transform.localScale;
            radius = outsideRadius* transform.parent.localScale.x;
            ShopAppearanceService.ApplyBallSkin(_spriteRenderer);
            SetShieldVisual(false);
        }

        private void OnEnable()
        {
            OnGameEnded.OnEventRaised += Die;
            OnStartMoving.OnEventRaised += StartMovement; 
        }

        private void OnDisable()
        {
            OnGameEnded.OnEventRaised -= Die;
            OnStartMoving.OnEventRaised -= StartMovement;
        }

        private void StartMovement()
        {
            CoinRewardService.BeginRun();
            PowerUpRuntimeService.BeginRun(() => FindFirstObjectByType<ObstacleManager>()?.ClearActiveThreats());
            _powerUpContext = PowerUpRuntimeService.Current;
            scoreMultiplier = _powerUpContext.ScoreMultiplier;
            canMove = true;
        }

        private int scoreMultiplier = 1;

        private void Update()
        {
            if (!canMove)
                return;

            _powerUpContext?.Tick(Time.deltaTime);
            scoreMultiplier = _powerUpContext != null ? _powerUpContext.ScoreMultiplier : 1;
            SetShieldVisual(_powerUpContext != null && _powerUpContext.HasShield);

#if UNITY_EDITOR || DEVELOPMENT_BUILD
            if (Input.GetKeyDown(KeyCode.Alpha1))
                PowerUpRuntimeService.TryActivateForTesting("powerup.score_boost");
            if (Input.GetKeyDown(KeyCode.Alpha2))
                PowerUpRuntimeService.TryActivateForTesting("powerup.shield");
            if (Input.GetKeyDown(KeyCode.Alpha3))
                PowerUpRuntimeService.TryActivateForTesting("powerup.clear_threats");
#endif

            if (speed < maxSpeed)
                speed = Mathf.Min(speed + speedIncreaseRate * Time.deltaTime, maxSpeed);

            angle += speed * Time.deltaTime;
            angle %= 360f;

            bool clickedGameplayArea = Input.GetMouseButtonDown(0)
                && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject());

            if (clickedGameplayArea)
            {
                AudioManger.AudioManager.Instance.PlaySFX(SoundType.Move);
                isInside = !isInside;
                float target = isInside ? insideRadius * transform.parent.localScale.x : outsideRadius* transform.parent.localScale.x;
                DOTween.To(() => radius, r => radius = r, target, moveTime)
                       .SetEase(Ease.OutBack);
            }

            float rad = angle * Mathf.Deg2Rad;
            transform.position = center.position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * radius;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!canMove)
                return;

            if (other.CompareTag("Obsticle"))
            {
                if (_powerUpContext != null && _powerUpContext.TryConsumeShield())
                {
                    SetShieldVisual(false);
                    return;
                }

                CoinRewardService.AwardForRun(_score);
                OnGameEnded.Raise();
            }
            else
            {
                _score += increasedScoreByPickingStars * scoreMultiplier;
                OnScoreChanged.Raise(_score);
                AudioManger.AudioManager.Instance.PlaySFX(SoundType.Score);
            }
        }

        private void Die()
        {
            AudioManger.AudioManager.Instance.PlaySFX(SoundType.Explosion);
            speed = 0;

            if (dieParticle)
                dieParticle.Play();
            
            Sequence dieSequence = DOTween.Sequence();
            dieSequence.Append(transform.DOScale(Vector3.zero, dieScaleTime).SetEase(Ease.InBack));
            dieSequence.Join(transform.DORotate(new Vector3(0, 0, 720f), dieRotationTime, RotateMode.FastBeyond360));
            
            if (_spriteRenderer)
                dieSequence.Join(_spriteRenderer.DOFade(0f, dieFadeTime));

            dieSequence.OnComplete(() =>
            {
                float rad = 0f;
                transform.position = center.position + new Vector3(Mathf.Cos(rad), Mathf.Sin(rad), 0) * radius;
                
                gameObject.SetActive(false);
                DOTween.Kill(transform);
                
                if (_spriteRenderer)
                    _spriteRenderer.color = _firstColor;
                
                angle = 0f;
                radius = outsideRadius* transform.parent.localScale.x;
                transform.localScale = _firstLocalScale;
                isInside = false;
                canMove = false;
                speed = _firstSpeed;
                _score = 0;
                scoreMultiplier = 1;
                PowerUpRuntimeService.EndRun();
                _powerUpContext = null;
                SetShieldVisual(false);
            });
        }

        private void SetShieldVisual(bool active)
        {
            if (shieldVisual != null && shieldVisual.activeSelf != active)
                shieldVisual.SetActive(active);
        }
    }
    
}
