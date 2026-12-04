using System.ComponentModel.Design.Serialization;

[System.Serializable]
public class PlayerPosition
{
    public int index;
    public int currentLap;
    public bool ridingLift;
    public int checkValue;
    public int checkpointIndex;
    public float checkpointProgress;
    public bool finished;

    public PlayerPosition(int index, int lap, bool onLift, int checkValue, int checkpoint, float checkProgress, bool isFinished)
    {
        this.index = index;
        ridingLift = onLift;
        currentLap = lap;
        checkpointIndex = checkpoint;
        checkpointProgress = checkProgress;
        this.checkValue = checkValue;
        finished = isFinished;
    }
}