# PromptGenerator

エージェントに渡す依頼プロンプトを生成する、クロスプラットフォームの.NET 10 CLIアプリケーションです。

## 必要環境

- .NET 10 SDK
- macOS または Windows

## 実行方法

リポジトリのルートディレクトリで実行します。

### 依頼内容を直接入力

```bash
dotnet run --project src/PromptGenerator -- "README.mdを作成してください" --doc=standard --type=markdown
```

### テキストファイルから依頼内容を読み込む

```bash
dotnet run --project src/PromptGenerator -- --request-file "./requests/readmePlan.txt" --doc=standard --type=markdown
```

### プログラム生成向け

```bash
dotnet run --project src/PromptGenerator -- "設定ファイルを読み込むCLIを作成してください" --code=standard
```

### ヘルプ

```bash
dotnet run --project src/PromptGenerator -- --help
```

## オプション

| オプション | 値 | 説明 |
|---|---|---|
| 位置引数 | 任意の文字列 | 依頼本文を直接指定 |
| `--request-file` | ファイルパス | 依頼本文をUTF-8テキストファイルから読み込む |
| `--doc` | `short` / `standard` | 文書生成向け要求プリセット |
| `--code` | `short` / `standard` | プログラム生成向け要求プリセット |
| `--type` | 任意の形式名 | 成果物の出力形式を指定 |

依頼本文の直接入力と `--request-file` は同時に指定できません。また、`--doc` と `--code` も同時に指定できません。

オプションは `--doc=standard` と `--doc standard` のどちらの書式でも指定できます。

## 出力

実行時のカレントディレクトリに `.temp` フォルダを作成し、その中へ日時と一意な識別子を含む `.txt` ファイルを出力します。文字コードはUTF-8（BOMなし）です。

`.temp`、`bin`、`obj` はGit管理対象外です。

## 現在の制約

- 依頼ファイルはテキストファイルとして読み込みます。文字コードはUTF-8を想定します。
- `--type` は形式名をプロンプトへ記載するだけで、成果物自体の変換・検証は行いません。
- `--doc` / `--code` のプリセットはコード内で定義しています。追加・変更は `PromptBuilder.cs` を編集します。
- GitHubファイルや複数の参照ファイルをプロンプトへ自動添付する機能は未実装です。
