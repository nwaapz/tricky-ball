namespace Shop
{
    public static class PowerUpFactory
    {
        public static IPowerUpStrategy Create(PowerUpDefinition definition)
        {
            return definition == null ? null : definition.CreateStrategy();
        }
    }
}
