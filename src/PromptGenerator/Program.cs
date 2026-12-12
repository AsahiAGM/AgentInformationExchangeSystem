using System.Text;

namespace PromptGenerator;

internal static class Program
{
    private static int Main(string[] args)
    {
        try
        {
            CommandLineOptions options = CommandLineOptions.Parse(args);

            if (options.ShowHelp)
            {
                PrintHelp();
                return 0;
            }

            string request = options.RequestFile is not null
                ? File.ReadAllText(
                    Path.GetFullPath(options.RequestFile, Directory.GetCurrentDirectory()),
                    Encoding.UTF8)
                : options.RequestText!;

            if (string.IsNullOrWhiteSpace(request))
                throw new ArgumentException("依頼内容が空です。");

            string prompt = PromptBuilder.Build(
                request,
                options.DocumentPreset,
                options.CodePreset,
                options.OutputType);

            string outputDirectory = Path.Combine(Directory.GetCurrentDirectory(), ".temp");
            Directory.CreateDirectory(outputDirectory);

            string fileName = $"prompt_{DateTimeOffset.Now:yyyyMMdd_HHmmss_fff}_{Guid.NewGuid():N}.txt";
            string outputPath = Path.Combine(outputDirectory, fileName);

            File.WriteAllText(outputPath, prompt, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));

            Console.WriteLine("プロンプトを生成しました。");
            Console.WriteLine(Path.GetFullPath(outputPath));
            return 0;
        }
        catch (Exception ex) when (
            ex is ArgumentException or IOException or UnauthorizedAccessException or
            NotSupportedException)
        {
            Console.Error.WriteLine($"エラー: {ex.Message}");
            Console.Error.WriteLine("使い方を確認するには --help を指定してください。");
            return 1;
        }
    }

    private static void PrintHelp()
    {
        Console.WriteLine("""
        PromptGenerator

        Usage:
          promptgen "依頼内容" [options]
          promptgen --request-file "path/to/request.txt" [options]

        Options:
          --request-file <path>  依頼本文をテキストファイルから読み込む
          --doc <preset>         文書生成要求: short | standard
          --code <preset>        プログラム生成要求: short | standard
          --type <format>        成果物の形式を指定する (例: markdown, yaml, json)
          --help, -h             ヘルプを表示する

        Notes:
          - 直接入力と --request-file は同時に指定できません。
          - --doc と --code は同時に指定できません。
          - --doc / --code を省略した場合は共通要求のみを適用します。
          - 出力先はカレントディレクトリ直下の .temp フォルダです。

        Examples:
          promptgen "README.mdを作成してください" --doc=standard --type=markdown
          promptgen --request-file "./requests/readmePlan.txt" --doc standard --type markdown
          promptgen "設定ファイルを読み込むCLIを作成してください" --code=standard
        """);
    }
}
