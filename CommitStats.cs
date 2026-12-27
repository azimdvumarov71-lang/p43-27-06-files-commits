using System.Collections.Generic;

class CommitStats
{
    public static Dictionary<string, int> ByAuthor(List<Commit> commits)
    {
        Dictionary<string, int> counts = new Dictionary<string, int>();
        foreach (Commit commit in commits)
        {
            if (counts.ContainsKey(commit.Author))
                counts[commit.Author]++;
            else
                counts[commit.Author] = 1;
        }
        return counts;
    }

    public static int BusiestHour(List<Commit> commits)
    {
        int[] hours = new int[24];
        foreach (Commit commit in commits)
            hours[commit.Hour]++;
        int best = -1;
        int bestCount = 0;
        for (int hour = 0; hour < 24; hour++)
        {
            if (hours[hour] > bestCount)
            {
                bestCount = hours[hour];
                best = hour;
            }
        }
        return best;
    }
}