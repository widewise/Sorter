namespace Sorter.Entities;

public sealed class Record : IComparable<Record>
{
    private const char Separator = '.';

    public Record(int number, string text)
    {
        this.Number = number;
        this.Text = text;
    }

    public Record(string line)
    {
        var indexOfSeparator = line.IndexOf(Separator);

        if (indexOfSeparator < 0)
        {
            throw new ArgumentException("Invalid line format");
        }

        this.Number = int.Parse(line.Substring(startIndex: 0, indexOfSeparator));
        this.Text = line.Substring(indexOfSeparator + 2);
    }

    private int Number { get; }
    private string Text { get; }

    public override string ToString() => $"{this.Number}. {this.Text}";

    public int CompareTo(Record? other)
    {
        if (other is null)
        {
            return 1;
        }

        var compareTestResult = string.Compare(this.Text, other.Text, StringComparison.Ordinal);
        return compareTestResult != 0
            ? compareTestResult
            : this.Number.CompareTo(other.Number);
    }
}
