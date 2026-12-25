namespace Re4QuadSRC.Enums
{
    public enum TriggerZoneCategory : byte
    {
        Disable = 0x00, // Disable TriggerZone
        Category01 = 0x01, // TriggerZone Box (Use 4 points)
        Category02 = 0x02, // TriggerZone Cylinder (Use 1 point and Radius)
        //Categoty03 = 0x03, // TriggerZone Sphere // Não é uma simples esfera, aparentemente não funciona no jogo.
        AnotherValue = 0xFF // Another Value: Disable TriggerZone
    }
}
