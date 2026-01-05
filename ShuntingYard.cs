static int Prec(string op) => op switch { "^" => 3, "*" or "/" => 2, "+" or "-" => 1, _ => 0 };
static bool RightAssoc(string op) => op == "^";
static bool IsOp(string t) => t is "+" or "-" or "*" or "/" or "^";

public static List<string> InfixToPostfix(List<string> tokens)
{
    var output = new List<string>();
    var st = new Stack<string>();

    foreach (var t in tokens)
    {
        if (int.TryParse(t, out _)) output.Add(t);
        else if (t == "(") st.Push(t);
        else if (t == ")")
        {
            while (st.Count > 0 && st.Peek() != "(") output.Add(st.Pop());
            if (st.Count == 0) throw new Exception("Mismatched parentheses");
            st.Pop(); // pop '('
        }
        else if (IsOp(t))
        {
            while (st.Count > 0 && IsOp(st.Peek()))
            {
                var top = st.Peek();
                bool higher = Prec(top) > Prec(t);
                bool equalAndLeft = Prec(top) == Prec(t) && !RightAssoc(t);
                if (higher || equalAndLeft) output.Add(st.Pop());
                else break;
            }
            st.Push(t);
        }
        else throw new Exception($"Unknown token: {t}");
    }

    while (st.Count > 0)
    {
        var x = st.Pop();
        if (x is "(" or ")") throw new Exception("Mismatched parentheses");
        output.Add(x);
    }
    return output;
}
