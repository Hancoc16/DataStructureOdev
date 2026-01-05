public static void Hanoi(int n, char from, char aux, char to, List<string> moves)
{
    if (n <= 0) return;
    Hanoi(n - 1, from, to, aux, moves);
    moves.Add($"{from} -> {to}");
    Hanoi(n - 1, aux, from, to, moves);
}
