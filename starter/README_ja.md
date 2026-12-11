# McRemote C# Jupyter スターター

C# を使って、Jupyter Notebook 上で 1 セルずつブロック設置・読み戻し・マイクラ課題の入口（1個 → 柱 → 消す）を試すスタートガイドです。
一度ペアリングした接続を保ったまま、1 セルだけ書き換えて何度も試せます。

## 1. ライブラリのビルドと接続先の用意（初回のみ）

リポジトリの根でライブラリをビルドし、接続設定ファイル `starter/Param.csx` をテンプレートから作成します。

```sh
mise exec -- dotnet build MinecraftRemote.Client.sln --configuration Release
cp starter/Param.template.csx starter/Param.csx
```

`starter/Param.csx` を開き、接続したいサーバーに合わせて `Host` / `Port` のコメント（`//`）を切り替えられます（`Param.csx` は `.gitignore` により Git 管理外です）。

- `127.0.0.1:25575` — ローカルの Paper + McRemote サーバー（既定）
- `127.0.0.1:25585` — ローカルの .NET 箱庭サーバー
- `sb.mc-remote.com:25575` — 公式マイクラ箱庭サーバー（protocol `24.0.0`）
- `dotnet-sb.mc-remote.com:25586` — 公式 .NET 箱庭サーバー（protocol `24.0.0`）

最新の公開サーバー情報は [mc-remote.com](https://mc-remote.com/) も確認してください。

## 2A. VS Code「Jupyter」拡張／JupyterLab で使う（おすすめ）

Python 版や Rust 版と同じ手順・UI で使う方法です。最初にリポジトリの根で `.NET Interactive` ツールを復元し、Jupyter カーネルを登録します（PC ごとに 1 回だけ）。

```sh
mise exec -- dotnet tool restore
mise exec -- dotnet interactive jupyter install
```

### VS Code で開く

1. リポジトリの根を VS Code で開き、推奨拡張「Jupyter」（`ms-toolsai.jupyter`）を入れます。
2. [notebooks/playground.ipynb](notebooks/playground.ipynb) を開きます。
3. 右上の「カーネルの選択」から **`Jupyter Kernel...` → `.NET (C#)`** を選びます。

### ブラウザの JupyterLab で開く場合（`uv` 経由）

```sh
uvx --from jupyterlab jupyter lab starter/notebooks/playground.ipynb
```

## 2B. VS Code「Polyglot Notebooks」拡張で使う（Python／Jupyter CLI 不要）

Python や `jupyter` コマンドを入れずに C# だけで試す場合は、VS Code に「Polyglot Notebooks」（`ms-dotnettools.dotnet-interactive-vscode`）拡張を入れて [notebooks/playground.ipynb](notebooks/playground.ipynb) を開きます。

## 使うときの注意

- **変更範囲と片付け**: このノートブックは、建築原点から相対位置 `(5, y_sea + 5, 5)` と `(6, y_sea + 5..y_sea + 9, 5)` の **実ワールドのブロックを置換** します。空き地で試してください。5 番目のセルで `air` へ戻せますが、元のブロックの種類・状態・チェスト等の中身まで復元するものではありません（完全な復元にはワールドのバックアップが必要です）。
- **上から「すべて実行 (Run All)」はしない**: 試したいセルだけを選んで 1 つずつ実行してください。
- **再ビルド・設定変更の後はカーネルを再起動 (Restart)**: `Param.csx` やライブラリを書き換えた後は、カーネルを再起動して読み込み・接続セルからやり直してください。
- **長い処理を止めたいとき**: 実行中のセルは停止ボタン（`■`）で止められます。
- **`warning CS1701` について**: セル出力に `Newtonsoft.Json` が参照する標準ライブラリの版差に関する `warning CS1701` が表示されることがありますが、実行や動作には影響しません。
- **共有・Git 保存時の注意**: 標準の Jupyter カーネルで実行すると、セルの出力 HTML に `.NET Interactive` のローカル IP 情報が含まれることがあります。ノートブックを他の人と共有したり Git に保存したりする前には、必ず **「すべての出力をクリア (Clear All Outputs)」** してください。
