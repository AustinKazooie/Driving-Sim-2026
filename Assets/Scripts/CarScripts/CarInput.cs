[System.Serializable]
public class CarInput 
{
    public float throttle; //0-1
    public float brake; //0-1
    public float clutch; //0-1
    public float steering; //-1-1
    public int gear; // -1 (Reverse), 0 (Neutral), 1+ (Gear)
}
