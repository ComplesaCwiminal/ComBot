using static Server.Controllers.TerminalController;

public static class Output {
    public static MemoryStream output = new();
    public enum LogOutputs {
        Console = 0b01,
        File    = 0b10,
        All     = 0b11  
    }
    public static void Log(LogOutputs outputType, string format, params object[] objects) {
        int timeOut = 300;
        // Format the string
        var output = String.Format(format, objects);

        // Output to the log file if requested.
        if ((outputType & LogOutputs.File) != 0)
        {
            Task.Run(() =>
            {
                bool completed = false;
                int attempts = 0;
                while (!completed || attempts >= timeOut) {
                    attempts++;
                    try
                        {
                            StreamWriter sw = File.AppendText("Bot Log.txt");
                            sw.WriteLine(output);
                            sw.Close();
                            completed = true;
                        }
                        catch (IOException ex)
                        {
                            // :(
                        }
                    }
                }
            );
        }
        // Output to the console if requested.
        if ((outputType & LogOutputs.Console) != 0) {
            StreamWriter sw = new(Output.output);
            sw.WriteLine(output);
            sw.Flush();
            Console.WriteLine("\r" + output);
            SendMessageStatic("Bot Log", "./BotLogIcon128px.png", "-5 ", output, DateTime.Now);
        }
    }
    public static void Log(string format, params object[] objects) {
        Log(LogOutputs.All, format, objects);
    }
    public static int NonConsoleBlockDrawingWidth = 95;
    public static int MinBlockDrawingWidth = 25;
    private static int _ActualBlockDrawingWidth = 0;
    private static int ActualBlockDrawingWidth {
        get {
            // Verify the value.
            if (_ActualBlockDrawingWidth <= 3) {
                if (MinBlockDrawingWidth <= 3 || NonConsoleBlockDrawingWidth <= 3) {
                    Log(LogOutputs.All, "DEVELOPER WARNING: Block logging used with NonConsoleBlockLoggingWidth and/or MinBlockLoggingWidth set to invalid values!");
                    Log(LogOutputs.All, "DEVELOPER WARNING: Additionally, it is possible that it was also used without running BeginBlockLog first.");
                } else {
                    Log(LogOutputs.All, "DEVELOPER WARNING: Block logging used without running BeginBlockLog!");
                }
                // Return a sane fallback value.
                return 80;
            }
            return _ActualBlockDrawingWidth;
        }
        set {
            _ActualBlockDrawingWidth = value;
        }
    }
    private static LogOutputs BlockLoggingOutputs = LogOutputs.All;
    private static void BlockDrawingVBorder(string chars) {
        char hLeftChar   = chars[0];
        char hCenterChar = chars[1];
        char hRightChar  = chars[2];
        StringBuilder output = new();
        output.EnsureCapacity(ActualBlockDrawingWidth);
        output.Append(hLeftChar);
        for (int i = 1; i < ActualBlockDrawingWidth - 1; i++) {
            output.Append(hCenterChar);
        }
        output.Append(hRightChar);
        Log(BlockLoggingOutputs, output.ToString());
    }
    public static string TableChars = "▄▄▄" +
                                      "█ █" +
                                      "▀▀▀";
    public static string TableSeparators = " ┃ " + 
                                           "━╋━" +
                                           " ┃ ";
    public static string BlockLogChars = "▄▄▄" +
                                         "█░█" +
                                         "▀▀▀";
    // An interesting use case of Math.Max and Max.Min is used here:
    // They can be used to make sure values are at least or at most a specific value, but not both.
    // For making sure a value is between two numbers, it can be used this way, but it is easier and
    // more understandable to use Math.Clamp instead.
    // However, which one to use is counter-intuitive -
    // Math.Max needs to be used to keep an unchecked value AT LEAST the specified value, and
    // Math.Min needs to be used to keep an unchecked value AT MOST the specified value.
    public static void BeginBlockLog(LogOutputs outputType) {
        BlockLoggingOutputs = outputType;
        ActualBlockDrawingWidth = ((outputType & LogOutputs.Console) != 0) ? Math.Max(Console.WindowWidth, MinBlockDrawingWidth) : NonConsoleBlockDrawingWidth;
        BlockDrawingVBorder(BlockLogChars.Substring(0, 3));
    }
    public static void BlockLog(string text) {
        string vMiddleChars = BlockLogChars.Substring(3, 3);
        char hLeftChar   = vMiddleChars[0];
        char hCenterChar = vMiddleChars[1];
        char hRightChar  = vMiddleChars[2];
        var input = text.Split('\n');
        foreach (var line in input) {
            var lines = Math.Max(line.Length / (ActualBlockDrawingWidth - 2), 1);
            StringBuilder output = new();
            output.EnsureCapacity((ActualBlockDrawingWidth * lines) + (lines - 1));
            output.Append(hLeftChar);
            for (int i = 1; i < ActualBlockDrawingWidth - 1; i++) {
                output.Append(hCenterChar);
            }
            output.Append(hRightChar);
            var baseStr = output.ToString();
            for (int i = 1; i < lines; i++) {
                output.Append('\n');
                output.Append(baseStr);
            }
            if (lines == 1) {
                // Make sure the minimum X stays at least 1.
                int minX = Math.Max((ActualBlockDrawingWidth / 2) - (line.Length / 2), 1);
                int textLength = line.Length;
                for (int i = 0; i < textLength; i++) {
                    output[i + minX] = line[i];
                }
            } else {
                for (int i = 0; i < line.Length; i++) {
                    // ActualBlockLoggingWidth - 2 is the maximum width of the line taking into account the outer characters.
                    // i / (ActualBlockLoggingWidth - 2) returns the current line.
                    // Since they're both integers, the resulting decimal in the division is stripped.
                    // Multiplied by 3 to include the outer characters and the newline, which should be ignored.
                    int currentLine = i / (ActualBlockDrawingWidth - 2);
                    int j = i + ((i / (ActualBlockDrawingWidth - 2)) * 3);
                    output[j] = line[i];
                }
            }
            //output.Replace(' ', innerChar);
            Log(BlockLoggingOutputs, output.ToString());
        }
    }
    public static void EndBlockLog() {
        BlockDrawingVBorder(BlockLogChars.Substring(6, 3));
        // Make sure it is known when block logging is used incorrectly.
        ActualBlockDrawingWidth = 0;
    }
}