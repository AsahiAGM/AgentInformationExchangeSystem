namespace PromptGenerator;

internal sealed record CommandLineOptions(
    string? RequestText,
    string? RequestFile,
    string? DocumentPreset,
    string? CodePreset,
    string? OutputType,
    bool ShowHelp)
{
    public static CommandLineOptions Parse(string[] args)
    {
        string? requestText = null;
        string? requestFile = null;
        string? documentPreset = null;
        string? codePreset = null;
        string? outputType = null;
        bool showHelp = false;

        for (int i = 0; i < args.Length; i++)
        {
            string arg = args[i];

            if (arg is "--help" or "-h")
            {
                showHelp = true;
                continue;
            }

            if (!arg.StartsWith("--", StringComparison.Ordinal))
            {
                if (requestText is not null)
                    throw new ArgumentException("依頼内容を位置引数で複数指定することはできません。");

                requestText = arg;
                continue;
            }

            (string name, string? value) = SplitOption(arg);

            if (value is null)
            {
                if (i + 1 >= args.Length || args[i + 1].StartsWith("--", StringComparison.Ordinal))
                    throw new ArgumentException($"オプション '{name}' の値が指定されていません。");

                value = args[++i];
            }

            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException($"オプション '{name}' の値を空にすることはできません。");

            switch (name)
            {
                case "--request-file":
                    EnsureNotSet(requestFile, name);
                    requestFile = value;
                    break;

                case "--doc":
                    EnsureNotSet(documentPreset, name);
                    documentPreset = value;
                    break;

                case "--code":
                    EnsureNotSet(codePreset, name);
                    codePreset = value;
                    break;

                case "--type":
                    EnsureNotSet(outputType, name);
                    outputType = value;
                    break;

                default:
                    throw new ArgumentException($"未知のオプションです: {name}");
            }
        }

        if (showHelp)
            return new CommandLineOptions(null, null, null, null, null, true);

        if (requestText is not null && requestFile is not null)
            throw new ArgumentException("依頼内容の直接入力と --request-file は同時に指定できません。");

        if (requestText is null && requestFile is null)
            throw new ArgumentException("依頼内容を位置引数または --request-file で指定してください。");

        if (documentPreset is not null && codePreset is not null)
            throw new ArgumentException("--doc と --code は同時に指定できません。");

        ValidatePreset("--doc", documentPreset);
        ValidatePreset("--code", codePreset);

        return new CommandLineOptions(
            requestText, requestFile, documentPreset, codePreset, outputType, false);
    }

    private static (string Name, string? Value) SplitOption(string arg)
    {
        int separator = arg.IndexOf('=');
        return separator < 0
            ? (arg, null)
            : (arg[..separator], arg[(separator + 1)..]);
    }

    private static void EnsureNotSet(string? currentValue, string optionName)
    {
        if (currentValue is not null)
            throw new ArgumentException($"オプション '{optionName}' は複数回指定できません。");
    }

    private static void ValidatePreset(string optionName, string? value)
    {
        if (value is not null && value is not ("short" or "standard"))
            throw new ArgumentException(
                $"'{optionName}' の値 '{value}' は未対応です。使用可能な値: short, standard");
    }
}
