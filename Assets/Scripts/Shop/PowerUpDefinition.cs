using UnityEngine;

namespace Shop
{
    public abstract class PowerUpDefinition : ScriptableObject
    {
        public abstract IPowerUpStrategy CreateStrategy();

        public virtual float GetDurationSeconds()
        {
            return 0f;
        }
    }
}
