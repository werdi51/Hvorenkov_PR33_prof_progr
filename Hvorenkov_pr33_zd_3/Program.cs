string[] lines = File.ReadAllLines("input.txt");
int n = int.Parse(lines[0]);

int[] stones = new int[n];
int rez = 0;

for (int i = 0; i < n; i++)
{
    stones[i] = int.Parse(lines[i+1]);
    rez += stones[i];
}
int diff = rez;

for (int j=0; j < (1<<n); j++)
{
    int sum = 0;
    for (int i = 0; i < n; i++)
    {
        if ((j & (1 << i)) != 0)
        {
            sum += stones[i];
        }

    }
    int contrsum=rez-sum;
    int secondDiff = Math.Abs(sum - contrsum);

    if (secondDiff < diff)
    {
        diff=secondDiff;
    }
    File.WriteAllText("output.txt", diff.ToString());
}
