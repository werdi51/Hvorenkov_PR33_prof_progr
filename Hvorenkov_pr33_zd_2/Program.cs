string[] lines = File.ReadAllLines("input.txt");
string[] firstline = lines[0].Split(' ');

int n = int.Parse(firstline[0]);
int c = int.Parse(firstline[1]);

int[] people = new int[n];
for (int i = 0; i < n; i++)
{
    people[i] = int.Parse(lines[i+1]);
}

int totalRez = 0;
for (int i = 0; i < n; i++)
{
    int smh = people[i] / 2 + 1;
    totalRez += smh*c;
}
File.WriteAllText("output.txt", totalRez.ToString());