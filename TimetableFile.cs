static class TimetableFile
{
    // Условие: README.md, пункт 2.
    public static List<Lesson> Load(string path)
    {
        var result = new List<Lesson>();
        if (!File.Exists(path))
            return result;

        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            Lesson? lesson = LessonParser.ParseLine(lines[i]);
            if (lesson != null)
                result.Add(lesson);
        }

        return result;
    }

    // Условие: README.md, пункт 3.
    public static List<int> BadLines(string path)
    {
        var result = new List<int>();
        if (!File.Exists(path))
            return result;

        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;

            if (LessonParser.ParseLine(lines[i]) == null)
                result.Add(i + 1);
        }

        return result;
    }
}
