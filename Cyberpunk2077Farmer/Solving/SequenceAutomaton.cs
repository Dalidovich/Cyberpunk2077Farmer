namespace Cyberpunk2077Farmer.Solving;

public sealed class SequenceAutomaton
{
    private readonly int[,] transitions;
    private readonly int[] outputs;
    private readonly int[,] reachable;

    public SequenceAutomaton(IReadOnlyList<int[]> sequences, int alphabetSize, IReadOnlyCollection<int> usableSymbols, int maxSteps)
    {
        var trie = new List<int[]> { NewNode(alphabetSize) };
        var trieOutputs = new List<int> { 0 };

        for (var index = 0; index < sequences.Count; index++)
        {
            var state = 0;
            foreach (var symbol in sequences[index])
            {
                if (trie[state][symbol] < 0)
                {
                    trie[state][symbol] = trie.Count;
                    trie.Add(NewNode(alphabetSize));
                    trieOutputs.Add(0);
                }

                state = trie[state][symbol];
            }

            trieOutputs[state] |= 1 << index;
        }

        StateCount = trie.Count;
        transitions = new int[StateCount, alphabetSize];
        outputs = trieOutputs.ToArray();
        var failure = new int[StateCount];
        var queue = new Queue<int>();

        for (var symbol = 0; symbol < alphabetSize; symbol++)
        {
            var child = trie[0][symbol];
            transitions[0, symbol] = child < 0 ? 0 : child;
            if (child > 0)
            {
                queue.Enqueue(child);
            }
        }

        while (queue.Count > 0)
        {
            var state = queue.Dequeue();
            outputs[state] |= outputs[failure[state]];
            for (var symbol = 0; symbol < alphabetSize; symbol++)
            {
                var child = trie[state][symbol];
                if (child < 0)
                {
                    transitions[state, symbol] = transitions[failure[state], symbol];
                }
                else
                {
                    failure[child] = transitions[failure[state], symbol];
                    transitions[state, symbol] = child;
                    queue.Enqueue(child);
                }
            }
        }

        reachable = new int[StateCount, maxSteps + 1];
        for (var steps = 1; steps <= maxSteps; steps++)
        {
            for (var state = 0; state < StateCount; state++)
            {
                var mask = 0;
                foreach (var symbol in usableSymbols)
                {
                    var next = transitions[state, symbol];
                    mask |= outputs[next] | reachable[next, steps - 1];
                }

                reachable[state, steps] = mask;
            }
        }
    }

    public int StateCount { get; }

    public int Next(int state, int symbol) => transitions[state, symbol];

    public int Completed(int state) => outputs[state];

    public int Reachable(int state, int steps) => reachable[state, steps];

    private static int[] NewNode(int alphabetSize) => Enumerable.Repeat(-1, alphabetSize).ToArray();
}
