public record struct Triplet(int Row, int Col, int Val);

public static List<Triplet> DenseToCOO(int[,] a)
{
    int m = a.GetLength(0), n = a.GetLength(1);
    var coo = new List<Triplet>();

    for (int i = 0; i < m; i++)
        for (int j = 0; j < n; j++)
            if (a[i, j] != 0)
                coo.Add(new Triplet(i, j, a[i, j]));

    return coo;
}
