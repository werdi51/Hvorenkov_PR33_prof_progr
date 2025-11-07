string[] lines = File.ReadAllLines("input.txt");
int n = int.Parse(lines[0]);
string[] V_T = lines[1].Split(' ');
int V = int.Parse(V_T[0]);
int T = int.Parse(V_T[1]);

int K = V * T % n;
File.WriteAllText("output.txt", K.ToString());